param(
    [string]$ProjectPath = "C:\Users\Public\Developpement\Cataloger\Cataloger",
    [string]$OutputPath = "C:\Users\Public\Developpement\Cataloger\Cataloger-model.xmi"
)

$script:idCounter = 2  # 0 and 1 reserved for root/package
$script:idMap = @{}

function Get-EaId($name) {
    if (-not $script:idMap.ContainsKey($name)) {
        $script:idMap[$name] = "EAID_{0:D8}" -f $script:idCounter
        $script:idCounter++
    }
    return $script:idMap[$name]
}

function ConvertTo-XmlEscape($str) {
    return [string]$str `
        -replace '&', '&amp;' `
        -replace '<', '&lt;' `
        -replace '>', '&gt;' `
        -replace '"', '&quot;' `
        -replace "'", '&apos;'
}

$allClasses = [System.Collections.Generic.List[hashtable]]::new()
$allInterfaces = [System.Collections.Generic.List[hashtable]]::new()
$allEnums = [System.Collections.Generic.List[hashtable]]::new()
$allRelationships = [System.Collections.Generic.List[hashtable]]::new()

function Get-ClassBody($content, $matchObj) {
    $startIdx = $matchObj.Index + $matchObj.Length
    $closeIdx = $content.IndexOf('}', $startIdx)
    if ($closeIdx -gt $startIdx) { return $content.Substring($startIdx, $closeIdx - $startIdx) }
    return ""
}

function Get-Properties($body) {
    $results = @()
    $rx = [regex]::new('(?:public\s+)?(?:virtual\s+)?(?:override\s+)?(\w+(?:<[^>]+>)?)\s+(\w+)\s*\{')
    foreach ($m in $rx.Matches($body)) {
        $results += @{ name = $m.Groups[2].Value; type = $m.Groups[1].Value }
    }
    return $results
}

function Get-Methods($body) {
    $results = @()
    $seen = [System.Collections.Generic.HashSet[string]]::new()
    $rx = [regex]::new('(?:public\s+)?(?:virtual\s+)?(?:override\s+)?(?:async\s+)?(?:\w+\s+)?(\w+)\s*\(([^)]*)\)')
    foreach ($m in $rx.Matches($body)) {
        $methodName = $m.Groups[1].Value
        if ($seen.Add($methodName)) {
            $results += @{ name = $methodName; parameters = $m.Groups[2].Value }
        }
    }
    return $results
}

$csFiles = Get-ChildItem -Path $ProjectPath -Filter "*.cs" -Recurse
Write-Host "Scanning $($csFiles.Count) .cs files..."

foreach ($file in $csFiles) {
    $content = [System.IO.File]::ReadAllText($file.FullName, [System.Text.Encoding]::UTF8)

    # Classes
    $classRx = [regex]::new('(?:public\s+)?(?:partial\s+)?(?:abstract\s+)?class\s+(\w+)(?:\s*:\s*([^{]+))?\s*\{')
    foreach ($m in $classRx.Matches($content)) {
        $className = $m.Groups[1].Value
        $baseStr   = $m.Groups[2].Value.Trim()
        $baseClass = if ($baseStr) { ($baseStr -split ',')[0].Trim() } else { $null }
        $body      = Get-ClassBody $content $m
        $props     = Get-Properties $body
        $meths     = Get-Methods $body

        $allClasses.Add(@{
            id         = Get-EaId $className
            name       = $className
            baseClass  = $baseClass
            properties = $props
            methods    = $meths
        })

        if ($baseStr -and $baseStr -ne 'Object') {
            foreach ($part in ($baseStr -split ',')) {
                $allRelationships.Add(@{ type = 'Inheritance'; source = $className; target = $part.Trim() })
            }
        }
    }

    # Interfaces
    $ifaceRx = [regex]::new('(?:public\s+)?interface\s+(\w+)(?:\s*:\s*([^{]+))?\s*\{')
    foreach ($m in $ifaceRx.Matches($content)) {
        $ifaceName = $m.Groups[1].Value
        $body      = Get-ClassBody $content $m
        $meths     = Get-Methods $body
        $allInterfaces.Add(@{ id = Get-EaId $ifaceName; name = $ifaceName; methods = $meths })
    }

    # Enums
    $enumRx = [regex]::new('(?:public\s+)?enum\s+(\w+)\s*\{([^}]+)\}')
    foreach ($m in $enumRx.Matches($content)) {
        $enumName = $m.Groups[1].Value
        $values   = ($m.Groups[2].Value -split ',') |
                    ForEach-Object { ($_.Trim() -split '=')[0].Trim() } |
                    Where-Object { $_ -ne '' }
        $allEnums.Add(@{ id = Get-EaId $enumName; name = $enumName; values = $values })
    }
}

# Build XMI
$sb = [System.Text.StringBuilder]::new()
[void]$sb.AppendLine('<?xml version="1.0" encoding="UTF-8"?>')
[void]$sb.AppendLine('<uml:Model xmi:version="20131001" xmlns:xmi="http://www.omg.org/spec/XMI/20131001" xmlns:uml="http://www.omg.org/spec/UML/20131001" name="CSharpModel" xmi:id="EAID_00000000">')
[void]$sb.AppendLine('  <packagedElement xmi:type="uml:Package" name="Cataloger" xmi:id="EAID_00000001">')

foreach ($cls in $allClasses) {
    [void]$sb.AppendLine("    <packagedElement xmi:type=`"uml:Class`" name=`"$(ConvertTo-XmlEscape $cls.name)`" xmi:id=`"$($cls.id)`">")
    foreach ($prop in $cls.properties) {
        [void]$sb.AppendLine("      <ownedAttribute name=`"$(ConvertTo-XmlEscape $prop.name)`" xmi:id=`"$(Get-EaId "$($cls.name).$($prop.name)")`" type=`"$(ConvertTo-XmlEscape $prop.type)`"/>")
    }
    foreach ($meth in $cls.methods) {
        [void]$sb.AppendLine("      <ownedOperation name=`"$(ConvertTo-XmlEscape $meth.name)`" xmi:id=`"$(Get-EaId "$($cls.name).$($meth.name)")`"/>")
    }
    [void]$sb.AppendLine("    </packagedElement>")
}

foreach ($iface in $allInterfaces) {
    [void]$sb.AppendLine("    <packagedElement xmi:type=`"uml:Interface`" name=`"$(ConvertTo-XmlEscape $iface.name)`" xmi:id=`"$($iface.id)`">")
    foreach ($meth in $iface.methods) {
        [void]$sb.AppendLine("      <ownedOperation name=`"$(ConvertTo-XmlEscape $meth.name)`" xmi:id=`"$(Get-EaId "$($iface.name).$($meth.name)")`"/>")
    }
    [void]$sb.AppendLine("    </packagedElement>")
}

foreach ($en in $allEnums) {
    [void]$sb.AppendLine("    <packagedElement xmi:type=`"uml:Enumeration`" name=`"$(ConvertTo-XmlEscape $en.name)`" xmi:id=`"$($en.id)`">")
    foreach ($val in $en.values) {
        [void]$sb.AppendLine("      <ownedLiteral name=`"$(ConvertTo-XmlEscape $val)`" xmi:id=`"$(Get-EaId "$($en.name).$val")`"/>")
    }
    [void]$sb.AppendLine("    </packagedElement>")
}

foreach ($rel in $allRelationships) {
    $srcId = $script:idMap[$rel.source]
    $tgtId = $script:idMap[$rel.target]
    if ($srcId -and $tgtId) {
        $relId = Get-EaId "$($rel.source)->$($rel.target)"
        [void]$sb.AppendLine("    <packagedElement xmi:type=`"uml:Generalization`" xmi:id=`"$relId`" general=`"$tgtId`">")
        [void]$sb.AppendLine("      <source xmi:idref=`"$srcId`"/>")
        [void]$sb.AppendLine("      <target xmi:idref=`"$tgtId`"/>")
        [void]$sb.AppendLine("    </packagedElement>")
    }
}

[void]$sb.AppendLine("  </packagedElement>")
[void]$sb.AppendLine("</uml:Model>")

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)
[System.IO.File]::WriteAllText($OutputPath, $sb.ToString(), $utf8NoBom)

Write-Host ""
Write-Host "XMI generated: $OutputPath"
Write-Host "  Classes    : $($allClasses.Count)"
Write-Host "  Interfaces : $($allInterfaces.Count)"
Write-Host "  Enums      : $($allEnums.Count)"
Write-Host "  Relations  : $($allRelationships.Count)"
