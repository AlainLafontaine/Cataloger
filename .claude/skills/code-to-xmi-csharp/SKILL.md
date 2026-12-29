---
name: code-to-xmi-csharp
description: "Analyze C# code and generate Enterprise Architect XMI models. Triggers: when user asks to analyze C# code, generate UML diagram from C#, export C# to Enterprise Architect, or create XMI from .cs files. Supports single files and entire project folders (recursive scan). Generates XMI compatible with Enterprise Architect import."
compatibility: "Claude Code, Node.js 16+ required"
license: Proprietary
---

# C# Code to XMI Analysis

## Why this skill exists

When you have a C# codebase and want to **visualize its architecture in Enterprise Architect**, manually documenting classes, interfaces, enums, and relationships is tedious and error-prone.

This skill **automatically extracts** your C# code structure and generates **XMI files** that Enterprise Architect can import directly, creating a complete UML model with:
- All classes, interfaces, and enums
- Properties, methods, and their signatures
- Inheritance relationships
- Interface implementations
- Full project analysis (recursive scanning)

## Quick start

### Analyze a single C# file
```bash
node analyze-csharp-to-xmi.mjs ./MyClass.cs
# Output: MyClass-model.xmi
```

### Analyze a folder (entire project)
```bash
node analyze-csharp-to-xmi.mjs ./src/
# Output: src-model.xmi
```

### Analyze a WinForms or ASP.NET project
```bash
node analyze-csharp-to-xmi.mjs ./MyWinFormsApp/
# Recursively finds all .cs files and generates complete model
```

## What gets extracted

### Classes
- `public class`, `abstract class`, `partial class`
- Base class (single inheritance)
- All public properties with their types
- All public methods with parameters
- Inheritance relationships

### Interfaces
- `public interface`
- All method signatures
- Interface implementations by classes

### Enums
- `public enum`
- All enumeration values

### Relationships
- **Inheritance**: Class → Base Class
- **Interface Implementation**: Class → Interface
- Full UML-compliant structure

## Example: WinForms project

Given a DevExpress WinForms project with:
```csharp
public class UserForm : XtraForm
{
    public TextEdit userNameEdit { get; set; }
    public void LoadUser(int userId) { }
}

public interface IDataProvider
{
    User GetUser(int id);
}

public class SqlDataProvider : IDataProvider
{
    public User GetUser(int id) { }
}

public enum UserRole { Admin, User, Guest }
```

The generated XMI will contain all three types, methods, properties, and the implementation relationship between `SqlDataProvider` and `IDataProvider`.

## Usage in Claude Code

Copy `analyze-csharp-to-xmi.mjs` to your Claude Code project:

```bash
# Use it directly in scripts
node analyze-csharp-to-xmi.mjs /path/to/your/code

# Or from package.json
npm run analyze-csharp -- ./src/
```

The output `.xmi` file appears in your working directory.

## Importing into Enterprise Architect

1. **In Enterprise Architect**, go to **Tools → Import → XMI**
2. **Select** the generated `.xmi` file
3. **Complete** the import dialog
4. Your model appears with all classes, interfaces, enums, relationships, and properties fully documented
5. **Arrange** and style in EA's diagram editor as needed

## Output format

The script generates a **Enterprise Architect XMI 2.1 file** with:
- `<?xml version='1.0' encoding='windows-1252' ?>` (EA native encoding)
- Root `<xmi:XMI>` with EA-compatible namespaces (`http://schema.omg.org/spec/XMI/2.1`)
- `<xmi:Documentation exporter="Enterprise Architect" .../>` header
- Proper EA GUID format: `EAID_XXXXXXXX_XXXX_xxxx_XXXX_XXXXXXXXXXXX`
- Generalization nested inside the child class element
- Realization as top-level `packagedElement xmi:type="uml:Realization"` with `supplier`/`client`
- Full `<xmi:Extension>` section with `<elements>` and `<connectors>` (required by EA)
- Output file placed next to the analyzed file/folder

## Performance

- **Files under 1MB**: Instant
- **Projects under 100 files**: < 1 second
- **Large codebases**: Processes all `.cs` files recursively in background

For massive projects (1000+ files), the analysis is still fast; output XMI size depends on class count.

## Limitations & known behavior

| Limitation | Notes |
| --- | --- |
| Single inheritance only | C# supports multiple interfaces; all are captured, but for base class only the first is extracted |
| Generic types | `List<T>`, `Dictionary<K,V>` are captured as strings (e.g., "List<User>") |
| Nested classes | Detected but not deeply nested in the hierarchy |
| Private members | Ignored (only public analyzed) |
| Comments | Not included in XMI |
| Async/await | Signatures captured, keywords preserved |
| Decorators/Attributes | Not currently extracted |
| Namespace organization | Not preserved in UML hierarchy (all in one package) |

## Advanced: Handling complex projects

### Mixed WinForms + Entities
```bash
node analyze-csharp-to-xmi.mjs ./MyApp/
# Scans: Forms/, Models/, Services/, etc. recursively
```

### After import
- **Reorganize** classes into packages by folder/namespace in EA
- **Add** association relationships manually if needed
- **Enhance** property types and method parameters
- **Export** updated model back to XMI

## Troubleshooting

### No output file created
- Check file path exists: `ls -la /path/to/code`
- Ensure `.cs` files exist in the path
- Run from a directory you have write access to

### XMI won't import into EA
- Verify XML is valid: `xmllint model.xmi`
- EA requires XMI 2.1 format with `http://schema.omg.org/spec/XMI/2.1` namespace (not the 2013 version)
- Import via **Project → Import Package from XMI** (not "XMI Fragment")
- The `<xmi:Extension>` section is mandatory — without it EA ignores the content

### Classes/methods not detected
- Skill only processes `public` members (by design)
- Check if code uses unusual syntax (e.g., `public class` on multiple lines)
- Run with a simpler file first to debug: `node analyze-csharp-to-xmi.mjs MySimpleClass.cs`

---

## Related

- **Swift Code → XMI**: Use the companion `code-to-xmi-swift` skill
- **XMI Reference**: [OMG UML 2.1 XMI Interchange Format](https://www.omg.org/spec/UML/2.1/XMI/)
- **Enterprise Architect**: [Help on XMI Import](https://www.sparxsystems.com/)
