#!/usr/bin/env node

/**
 * Analyseur C# → XMI pour Enterprise Architect (format XMI 2.1 EA)
 * Usage: node analyze-csharp-to-xmi.mjs <chemin-fichier-ou-dossier> [nom-package]
 */

import fs from "fs";
import path from "path";
import { randomBytes } from "crypto";

class CSharpAnalyzer {
  constructor() {
    this.classes = [];
    this.interfaces = [];
    this.enums = [];
    this.relationships = [];
    this.idMap = new Map();
    this.localIdCounter = 1;
  }

  newGuid(prefix = "EAID") {
    const bytes = randomBytes(16);
    const h = bytes.toString("hex");
    const seg8  = h.substring(0, 8).toUpperCase();
    const seg4a = h.substring(8, 12).toUpperCase();
    const seg4b = h.substring(12, 16);
    const seg4c = h.substring(16, 20).toUpperCase();
    const seg12 = h.substring(20, 32).toUpperCase();
    return {
      xmiId:   `${prefix}_${seg8}_${seg4a}_${seg4b}_${seg4c}_${seg12}`,
      stdGuid: `{${seg8}-${seg4a}-${seg4b}-${seg4c}-${seg12}}`,
    };
  }

  getId(name, prefix = "EAID") {
    if (!this.idMap.has(name)) {
      this.idMap.set(name, this.newGuid(prefix));
    }
    return this.idMap.get(name).xmiId;
  }

  getStdGuid(name) {
    if (!this.idMap.has(name)) this.getId(name);
    return this.idMap.get(name).stdGuid;
  }

  nextLocalId() {
    return this.localIdCounter++;
  }

  isInterfaceName(name) {
    return this.interfaces.some((i) => i.name === name);
  }

  async analyzeFile(filePath) {
    const content = fs.readFileSync(filePath, "utf-8");
    this.parseContent(content);
  }

  async analyzeFolder(folderPath) {
    const entries = fs.readdirSync(folderPath, { recursive: true });
    for (const entry of entries) {
      if (typeof entry === "string" && entry.endsWith(".cs")) {
        await this.analyzeFile(path.join(folderPath, entry));
      }
    }
  }

  parseContent(content) {
    const noComments = content
      .replace(/\/\/[^\n]*/g, "")
      .replace(/\/\*[\s\S]*?\*\//g, "");

    // Enums
    const enumRegex = /(?:public\s+)?enum\s+(\w+)\s*\{([^}]+)\}/g;
    let match;
    while ((match = enumRegex.exec(noComments)) !== null) {
      const enumName = match[1];
      if (this.enums.some((e) => e.name === enumName)) continue;
      const values = match[2]
        .split(",")
        .map((x) => x.trim().replace(/\s*=\s*\S+/, "").trim())
        .filter((x) => x.length > 0 && /^\w+$/.test(x));
      this.enums.push({ id: this.getId(enumName), name: enumName, values });
    }

    // Interfaces
    const ifaceRegex = /(?:public\s+)?interface\s+(\w+)(?:<[^>]*>)?(?:\s*:\s*([^{]+))?\s*\{/g;
    while ((match = ifaceRegex.exec(noComments)) !== null) {
      const ifName = match[1];
      if (this.interfaces.some((i) => i.name === ifName)) continue;
      const extList = match[2]
        ? match[2].split(",").map((x) => x.trim().split("<")[0].trim()).filter(Boolean)
        : [];
      this.interfaces.push({
        id: this.getId(ifName),
        name: ifName,
        methods: this.extractMethods(noComments, ifName),
        extends: extList,
      });
      for (const ext of extList) {
        this.relationships.push({ type: "InterfaceExtends", source: ifName, target: ext });
      }
    }

    // Classes
    const classRegex =
      /(?:public\s+)?(?:partial\s+)?(?:abstract\s+)?(?:sealed\s+)?class\s+(\w+)(?:<[^>]*>)?(?:\s*:\s*([^{]+))?\s*\{/g;
    while ((match = classRegex.exec(noComments)) !== null) {
      const className = match[1];
      if (this.classes.some((c) => c.name === className)) continue;
      const isAbstract = /abstract\s+class/.test(match[0]);
      const parentList = match[2]
        ? match[2].split(",").map((x) => x.trim().split("<")[0].trim()).filter(Boolean)
        : [];

      this.classes.push({
        id: this.getId(className),
        name: className,
        isAbstract,
        parents: parentList,
        properties: this.extractProperties(noComments, className),
        methods: this.extractMethods(noComments, className),
      });

      for (const parent of parentList) {
        if (parent && parent !== "Object") {
          this.relationships.push({ type: "Extends", source: className, target: parent });
        }
      }
    }
  }

  extractClassBody(content, className) {
    const classMatch = new RegExp(
      `(?:class|interface)\\s+${className}(?:<[^>]*>)?[^{]*\\{`
    ).exec(content);
    if (!classMatch) return "";

    let depth = 0;
    const start = classMatch.index + classMatch[0].length;
    for (let i = start; i < content.length; i++) {
      if (content[i] === "{") depth++;
      else if (content[i] === "}") {
        if (depth === 0) return content.substring(start, i);
        depth--;
      }
    }
    return content.substring(start);
  }

  extractProperties(content, className) {
    const body = this.extractClassBody(content, className);
    if (!body) return [];

    const propRegex =
      /(?:public|protected)\s+(?:virtual\s+|override\s+|static\s+|readonly\s+|abstract\s+)*(\w+(?:<[^>]+>)?(?:\[\])?[?]?)\s+(\w+)\s*\{[^}]*(?:get|set)/g;
    const props = [];
    const seen = new Set();
    let m;
    while ((m = propRegex.exec(body)) !== null) {
      const name = m[2];
      if (!seen.has(name)) {
        props.push({ name, type: m[1] });
        seen.add(name);
      }
    }
    return props;
  }

  extractMethods(content, className) {
    const body = this.extractClassBody(content, className);
    if (!body) return [];

    const keywords = new Set(["if", "while", "for", "foreach", "switch", "catch", "using", "return", "new"]);
    const methodRegex =
      /(?:public|protected)\s+(?:virtual\s+|override\s+|static\s+|async\s+|abstract\s+)*(\w+(?:<[^>]+>)?)\s+(\w+)\s*\(([^)]*)\)/g;
    const methods = [];
    const seen = new Set();
    let m;
    while ((m = methodRegex.exec(body)) !== null) {
      const name = m[2];
      if (!seen.has(name) && !keywords.has(name)) {
        methods.push({ name, returnType: m[1], parameters: m[3] });
        seen.add(name);
      }
    }
    return methods;
  }

  mapType(typeName) {
    const primitives = {
      string: "EAJava_String", String: "EAJava_String",
      int: "EAJava_int", Int32: "EAJava_int",
      long: "EAJava_long", Int64: "EAJava_long",
      bool: "EAJava_boolean", Boolean: "EAJava_boolean",
      double: "EAJava_double", Double: "EAJava_double",
      float: "EAJava_float", Single: "EAJava_float",
      decimal: "EAJava_double",
      void: "EAJava_void",
      object: "EAJava_Object", Object: "EAJava_Object",
      char: "EAJava_char", byte: "EAJava_byte", short: "EAJava_short",
      DateTime: "EAJava_String", Guid: "EAJava_String",
    };
    const baseName = typeName.replace(/[<>?\[\]].*/g, "");
    if (primitives[baseName]) return primitives[baseName];
    if (this.idMap.has(baseName)) return this.idMap.get(baseName).xmiId;
    return null;
  }

  x(str) {
    return String(str)
      .replace(/&/g, "&amp;")
      .replace(/</g, "&lt;")
      .replace(/>/g, "&gt;")
      .replace(/"/g, "&quot;")
      .replace(/'/g, "&apos;");
  }

  generateXMI(packageName = "Model") {
    const now = new Date().toISOString().replace("T", " ").substring(0, 19);
    const pkgId    = this.getId(`__pkg__${packageName}`, "EAPK");
    const pkgGuid  = this.getStdGuid(`__pkg__${packageName}`);
    const pkgEaid  = pkgId.replace("EAPK_", "EAID_");

    // Resolve relationship types after all files are parsed
    const ifaceNames = new Set(this.interfaces.map((i) => i.name));
    const rels = this.relationships.map((r) => {
      if (r.type === "Extends") {
        return { ...r, type: ifaceNames.has(r.target) ? "Realization" : "Generalization" };
      }
      return r;
    });

    // ── UML SECTION ──────────────────────────────────────────────────────────
    let uml = "";

    for (const cls of this.classes) {
      const genRels  = rels.filter((r) => r.source === cls.name && r.type === "Generalization");
      const realRels = rels.filter((r) => r.source === cls.name && r.type === "Realization");

      uml += `<packagedElement xmi:type="uml:Class" xmi:id="${cls.id}" name="${this.x(cls.name)}" visibility="public"${cls.isAbstract ? ' isAbstract="true"' : ""}>`;

      for (const prop of cls.properties) {
        const propId = this.getId(`${cls.name}.${prop.name}`);
        const loId   = this.getId(`${cls.name}.${prop.name}.lo`);
        const hiId   = this.getId(`${cls.name}.${prop.name}.hi`);
        const typeRef = this.mapType(prop.type);
        uml += `<ownedAttribute xmi:type="uml:Property" xmi:id="${propId}" name="${this.x(prop.name)}" visibility="private" isStatic="false" isReadOnly="false" isDerived="false" isOrdered="false" isUnique="true" isDerivedUnion="false">`;
        uml += `<lowerValue xmi:type="uml:LiteralInteger" xmi:id="${loId}" value="0"/>`;
        uml += `<upperValue xmi:type="uml:LiteralInteger" xmi:id="${hiId}" value="1"/>`;
        if (typeRef) uml += `<type xmi:idref="${typeRef}"/>`;
        uml += `</ownedAttribute>`;
      }

      for (const gen of genRels) {
        const relId    = this.getId(`${gen.source}->${gen.target}`);
        const parentId = this.getId(gen.target);
        uml += `<generalization xmi:type="uml:Generalization" xmi:id="${relId}" general="${parentId}" isSubstitutable="true"/>`;
      }

      for (const op of cls.methods) {
        const opId = this.getId(`${cls.name}::${op.name}`);
        uml += `<ownedOperation xmi:type="uml:Operation" xmi:id="${opId}" name="${this.x(op.name)}" visibility="public" isStatic="false" isAbstract="${cls.isAbstract ? "true" : "false"}"/>`;
      }

      uml += `</packagedElement>`;

      for (const real of realRels) {
        const relId      = this.getId(`${real.source}=>${real.target}`);
        const clientId   = this.getId(real.source);
        const supplierId = this.getId(real.target);
        uml += `<packagedElement xmi:type="uml:Realization" xmi:id="${relId}" visibility="public" supplier="${supplierId}" client="${clientId}"/>`;
      }
    }

    for (const iface of this.interfaces) {
      uml += `<packagedElement xmi:type="uml:Interface" xmi:id="${iface.id}" name="${this.x(iface.name)}" visibility="public" isAbstract="true">`;
      for (const op of iface.methods) {
        const opId = this.getId(`${iface.name}::${op.name}`);
        uml += `<ownedOperation xmi:type="uml:Operation" xmi:id="${opId}" name="${this.x(op.name)}" visibility="public" isAbstract="true"/>`;
      }
      uml += `</packagedElement>`;
    }

    for (const en of this.enums) {
      uml += `<packagedElement xmi:type="uml:Enumeration" xmi:id="${en.id}" name="${this.x(en.name)}" visibility="public">`;
      for (const val of en.values) {
        const litId = this.getId(`${en.name}::${val}`);
        uml += `<ownedLiteral xmi:type="uml:EnumerationLiteral" xmi:id="${litId}" name="${this.x(val)}" visibility="public"/>`;
      }
      uml += `</packagedElement>`;
    }

    // ── EXTENSION: ELEMENTS ───────────────────────────────────────────────────
    let extElems = "";
    const localMap = new Map();
    const nextLocal = (key) => {
      if (!localMap.has(key)) localMap.set(key, this.nextLocalId());
      return localMap.get(key);
    };

    // Package element
    extElems += `<element xmi:idref="${pkgId}" xmi:type="uml:Package" name="${this.x(packageName)}" scope="public">`;
    extElems += `<model package2="${pkgEaid}" package="${pkgId}" tpos="0" ea_localid="${nextLocal("__pkg__")}" ea_eleType="package"/>`;
    extElems += `<properties isSpecification="false" sType="Package" nType="0" scope="public"/>`;
    extElems += `<project author="" version="1.0" phase="1.0" created="${now}" modified="${now}" complexity="1" status="Proposed"/>`;
    extElems += `<code gentype="Java"/>`;
    extElems += `<style appearance="BackColor=-1;BorderColor=-1;BorderWidth=-1;FontColor=-1;VSwimLanes=1;HSwimLanes=1;BorderStyle=0;"/>`;
    extElems += `<tags/><xrefs/>`;
    extElems += `<extendedProperties tagged="0" package_name="Model"/>`;
    extElems += `<packageproperties version="1.0"/>`;
    extElems += `<paths/><times created="${now}" modified="${now}"/>`;
    extElems += `<flags iscontrolled="0" isprotected="0" usedtd="0" logxml="0" packageFlags="isModel=1;VICON=3;"/>`;
    extElems += `</element>`;

    for (const cls of this.classes) {
      const clsLocalId = nextLocal(cls.name);
      const clsRels    = rels.filter((r) => r.source === cls.name || r.target === cls.name);

      extElems += `<element xmi:idref="${cls.id}" xmi:type="uml:Class" name="${this.x(cls.name)}" scope="public">`;
      extElems += `<model package="${pkgId}" tpos="0" ea_localid="${clsLocalId}" ea_eleType="element"/>`;
      extElems += `<properties isSpecification="false" sType="Class" nType="0" scope="public" isRoot="false" isLeaf="false" isAbstract="${cls.isAbstract ? "true" : "false"}" isActive="false"/>`;
      extElems += `<project author="" version="1.0" phase="1.0" created="${now}" modified="${now}" complexity="1" status="Proposed"/>`;
      extElems += `<code gentype="Java"/>`;
      extElems += `<style appearance="BackColor=-1;BorderColor=-1;BorderWidth=-1;FontColor=-1;VSwimLanes=1;HSwimLanes=1;BorderStyle=0;"/>`;
      extElems += `<tags/><xrefs/>`;
      extElems += `<extendedProperties tagged="0" package_name="${this.x(packageName)}"/>`;

      if (cls.properties.length > 0) {
        extElems += `<attributes>`;
        for (let i = 0; i < cls.properties.length; i++) {
          const prop      = cls.properties[i];
          const propId    = this.getId(`${cls.name}.${prop.name}`);
          const propGuid  = this.getStdGuid(`${cls.name}.${prop.name}`);
          const propLocal = nextLocal(`${cls.name}.${prop.name}`);
          const typeStr   = prop.type.replace(/[<>?\[\]].*/g, "");
          extElems += `<attribute xmi:idref="${propId}" name="${this.x(prop.name)}" scope="Private">`;
          extElems += `<initial/><documentation/>`;
          extElems += `<model ea_localid="${propLocal}" ea_guid="${propGuid}"/>`;
          extElems += `<properties type="${this.x(typeStr)}" derived="0" precision="0" collection="false" length="0" static="0" duplicates="0" changeability="changeable"/>`;
          extElems += `<coords ordered="0" scale="0"/>`;
          extElems += `<containment containment="Not Specified" position="${i}"/>`;
          extElems += `<stereotype/><bounds lower="0" upper="1"/><options/><style/>`;
          extElems += `<styleex value="volatile=0;"/><tags/><xrefs/>`;
          extElems += `</attribute>`;
        }
        extElems += `</attributes>`;
      }

      const visibleRels = clsRels.filter(
        (r) => r.type === "Generalization" || r.type === "Realization"
      );
      if (visibleRels.length > 0) {
        extElems += `<links>`;
        for (const r of visibleRels) {
          const relId = r.type === "Realization"
            ? this.getId(`${r.source}=>${r.target}`)
            : this.getId(`${r.source}->${r.target}`);
          const srcId = this.getId(r.source);
          const tgtId = this.getId(r.target);
          if (r.type === "Generalization") {
            extElems += `<Generalization xmi:id="${relId}" start="${srcId}" end="${tgtId}"/>`;
          } else {
            extElems += `<Realisation xmi:id="${relId}" start="${srcId}" end="${tgtId}"/>`;
          }
        }
        extElems += `</links>`;
      }

      extElems += `</element>`;
    }

    for (const iface of this.interfaces) {
      const ifLocalId = nextLocal(iface.name);
      const ifRels    = rels.filter((r) => r.target === iface.name && r.type === "Realization");

      extElems += `<element xmi:idref="${iface.id}" xmi:type="uml:Interface" name="${this.x(iface.name)}" scope="public">`;
      extElems += `<model package="${pkgId}" tpos="0" ea_localid="${ifLocalId}" ea_eleType="element"/>`;
      extElems += `<properties isSpecification="false" sType="Interface" nType="0" scope="public" isRoot="false" isLeaf="false" isAbstract="true"/>`;
      extElems += `<project author="" version="1.0" phase="1.0" created="${now}" modified="${now}" complexity="1" status="Proposed"/>`;
      extElems += `<code gentype="Java"/>`;
      extElems += `<style appearance="BackColor=-1;BorderColor=-1;BorderWidth=-1;FontColor=-1;VSwimLanes=1;HSwimLanes=1;BorderStyle=0;"/>`;
      extElems += `<tags/><xrefs/>`;
      extElems += `<extendedProperties tagged="0" package_name="${this.x(packageName)}"/>`;
      if (ifRels.length > 0) {
        extElems += `<links>`;
        for (const r of ifRels) {
          const relId = this.getId(`${r.source}=>${r.target}`);
          const srcId = this.getId(r.source);
          const tgtId = this.getId(r.target);
          extElems += `<Realisation xmi:id="${relId}" start="${srcId}" end="${tgtId}"/>`;
        }
        extElems += `</links>`;
      }
      extElems += `</element>`;
    }

    for (const en of this.enums) {
      const enLocalId = nextLocal(en.name);
      extElems += `<element xmi:idref="${en.id}" xmi:type="uml:Enumeration" name="${this.x(en.name)}" scope="public">`;
      extElems += `<model package="${pkgId}" tpos="0" ea_localid="${enLocalId}" ea_eleType="element"/>`;
      extElems += `<properties isSpecification="false" sType="Enumeration" nType="0" scope="public" isRoot="false" isLeaf="false" isAbstract="false"/>`;
      extElems += `<project author="" version="1.0" phase="1.0" created="${now}" modified="${now}" complexity="1" status="Proposed"/>`;
      extElems += `<code gentype="Java"/>`;
      extElems += `<style appearance="BackColor=-1;BorderColor=-1;BorderWidth=-1;FontColor=-1;VSwimLanes=1;HSwimLanes=1;BorderStyle=0;"/>`;
      extElems += `<tags/><xrefs/>`;
      extElems += `<extendedProperties tagged="0" package_name="${this.x(packageName)}"/>`;
      extElems += `</element>`;
    }

    // ── EXTENSION: CONNECTORS ─────────────────────────────────────────────────
    let extConns = "";
    let connLocalId = 200;

    for (const r of rels) {
      if (r.type !== "Generalization" && r.type !== "Realization") continue;

      const relId  = r.type === "Realization"
        ? this.getId(`${r.source}=>${r.target}`)
        : this.getId(`${r.source}->${r.target}`);
      const srcId     = this.getId(r.source);
      const tgtId     = this.getId(r.target);
      const srcLocal  = localMap.get(r.source) ?? 0;
      const tgtLocal  = localMap.get(r.target) ?? 0;
      const srcType   = this.classes.some((c) => c.name === r.source) ? "Class" : "Interface";
      const tgtType   = this.classes.some((c) => c.name === r.target) ? "Class" : "Interface";
      const eaType    = r.type === "Realization" ? "Realisation" : "Generalization";

      extConns += `<connector xmi:idref="${relId}">`;
      extConns += `<source xmi:idref="${srcId}">`;
      extConns += `<model ea_localid="${srcLocal}" type="${srcType}" name="${this.x(r.source)}"/>`;
      extConns += `<role visibility="Public" targetScope="instance"/>`;
      extConns += `<type aggregation="none" containment="Unspecified"/>`;
      extConns += `<constraints/>`;
      extConns += `<modifiers isOrdered="false" changeable="none" isNavigable="false"/>`;
      extConns += `<style value="Union=0;Derived=0;AllowDuplicates=0;"/>`;
      extConns += `<documentation/><xrefs/><tags/>`;
      extConns += `</source>`;
      extConns += `<target xmi:idref="${tgtId}">`;
      extConns += `<model ea_localid="${tgtLocal}" type="${tgtType}" name="${this.x(r.target)}"/>`;
      extConns += `<role visibility="Public" targetScope="instance"/>`;
      extConns += `<type aggregation="none" containment="Unspecified"/>`;
      extConns += `<constraints/>`;
      extConns += `<modifiers isOrdered="false" changeable="none" isNavigable="true"/>`;
      extConns += `<style value="Union=0;Derived=0;AllowDuplicates=0;"/>`;
      extConns += `<documentation/><xrefs/><tags/>`;
      extConns += `</target>`;
      extConns += `<model ea_localid="${connLocalId++}"/>`;
      extConns += `<properties ea_type="${eaType}" direction="Source -&gt; Destination"/>`;
      extConns += `<modifiers isRoot="false" isLeaf="false"/>`;
      extConns += `<documentation/>`;
      extConns += `<appearance linemode="3" linecolor="-1" linewidth="0" seqno="0" headStyle="0" lineStyle="0"/>`;
      extConns += `<labels/><extendedProperties virtualInheritance="0"/>`;
      extConns += `<style/><xrefs/><tags/>`;
      extConns += `</connector>`;
    }

    // ── ASSEMBLE ──────────────────────────────────────────────────────────────
    return (
      `<?xml version='1.0' encoding='windows-1252' ?>\n` +
      `<xmi:XMI xmlns:xmi="http://schema.omg.org/spec/XMI/2.1" xmi:version="2.1" xmlns:uml="http://schema.omg.org/spec/UML/2.1" xmlns:GML="http://www.sparxsystems.com/profiles/GML/1.0" xmlns:thecustomprofile="http://www.sparxsystems.com/profiles/thecustomprofile/1.0" xmlns:NIEM_PSM_profile="http://www.omg.org/spec/NIEM-UML/20130801/NIEM_PSM_Profile">` +
      `<xmi:Documentation exporter="Enterprise Architect" exporterVersion="6.5" exporterID="1628"/>` +
      `<uml:Model xmi:type="uml:Model" name="EA_Model" visibility="public">` +
      `<packagedElement xmi:type="uml:Package" xmi:id="${pkgId}" name="${this.x(packageName)}" visibility="public">` +
      uml +
      `</packagedElement>` +
      `</uml:Model>` +
      `<xmi:Extension extender="Enterprise Architect" extenderID="6.5">` +
      `<elements>${extElems}</elements>` +
      `<connectors>${extConns}</connectors>` +
      `<diagrams/>` +
      `</xmi:Extension>` +
      `</xmi:XMI>`
    );
  }
}

async function main() {
  const args = process.argv.slice(2);
  if (args.length === 0) {
    console.error("Usage: node analyze-csharp-to-xmi.mjs <chemin-fichier-ou-dossier> [nom-package]");
    process.exit(1);
  }

  const target      = args[0];
  const packageName = args[1] || path.parse(target).name;
  const stat        = fs.statSync(target);
  const analyzer    = new CSharpAnalyzer();

  if (stat.isDirectory()) {
    await analyzer.analyzeFolder(target);
  } else {
    await analyzer.analyzeFile(target);
  }

  const xmi        = analyzer.generateXMI(packageName);
  const outputPath = path.join(
    path.dirname(target),
    `${path.parse(target).name}-model.xmi`
  );

  fs.writeFileSync(outputPath, Buffer.from(xmi, "latin1"));

  console.log(`Fichier XMI genere: ${outputPath}`);
  console.log(`Statistiques:`);
  console.log(`  Classes:    ${analyzer.classes.length}`);
  console.log(`  Interfaces: ${analyzer.interfaces.length}`);
  console.log(`  Enums:      ${analyzer.enums.length}`);
  console.log(`  Relations:  ${analyzer.relationships.length}`);
}

main().catch(console.error);
