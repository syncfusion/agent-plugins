# Syncfusion .NET ZIP (Compression) Library Skill

## Overview

Create, read, extract, update, and password-protect ZIP archives using the Syncfusion Compression library (`Syncfusion.Compression.Zip`).
This skill supports two operational modes — generating C# code for the user's project or executing tasks directly through a CSX script.

See **[SKILL.md](SKILL.md)** for the full intent-routing guide, rules, and limitations.

---

## Key Capabilities

- **Create:** files, streams, and folder trees to a `.zip` file or stream
- **Read & Extract:** list entries, read data, extract with path-traversal protection
- **Modify:** add, replace, remove, and merge entries
- **Security:** ZipCrypto and AES password protection

## Getting Started

### How to Integrate Skills

**Step 1: Checkout and copy the required skills**

Clone or download the Document-SDK-Skills repository and copy the **syncfusion-dotnet-zip** skill from the `skills/` directory.

**Step 2: Install the skill**

```
your-workspace/
├── .github/skills/          # or .claude/skills/ or .codestudio/skills/
│   └── syncfusion-dotnet-zip/
│       └── SKILL.md
├── your-project-files...
└── Program.cs
```

**Step 3: Verify and manage your skills**

Type `/skills` in the GitHub Copilot or Code Studio chat to access the Configure Skills menu.

**Step 4: Use skills**

```
/syncfusion-dotnet-zip Zip the data folder into output/data.zip
```

Or describe the task and let the agent load the skill automatically.

### Prerequisites

```bash
# .NET SDK 8+
dotnet --version

# dotnet-script (required for Mode 2)
dotnet tool install -g dotnet-script
```

### Syncfusion License

Place your license key in `SyncfusionLicense.txt` at the workspace root, or set the environment variable:

```bash
# Windows
set SYNCFUSION_LICENSE_KEY=your_key_here

# macOS/Linux
export SYNCFUSION_LICENSE_KEY=your_key_here
```

Get a free license: [Syncfusion Community License](https://www.syncfusion.com/products/communitylicense)

### NuGet Package

```bash
dotnet add package Syncfusion.Compression.Net.Core
```

See [references/nuget-packages.md](references/nuget-packages.md) for other application types.

---

## Example Prompts

#### Mode 1 — Code Generation

- "Show me Syncfusion code to zip all files in a folder, keeping subfolders."
- "How do I return a zip file from an ASP.NET Core endpoint using Syncfusion?"
- "Write code to create an AES-256 password-protected zip."
- "How do I safely extract an uploaded zip file?"

#### Mode 2 — Archive Operations

- "Zip `data/` into `output/data.zip`."
- "Extract `input/archive.zip` to `output/extracted/`."
- "Add `notes.txt` to `output/data.zip` and remove the `.tmp` entries."
- "List the entries in `input/archive.zip` with their sizes."

---

## Troubleshooting

| Issue | Solution |
|-------|----------|
| `dotnet script` not found | `dotnet tool install -g dotnet-script` |
| `Wrong Crc value` on a password-protected zip | Set `CheckCrc = false` before `Open` |
| AES requested but archive shows ZipCrypto | Add entries with `new ZipArchiveItem(...)`; see [references/encryption.md](references/encryption.md) |
| `'FileAttributes' is an ambiguous reference` | `using FileAttributes = Syncfusion.Compression.FileAttributes;` |
| `FileAttributes` does not exist in `Syncfusion.Compression` | .NET Framework package: remove the alias and use `System.IO.FileAttributes` |
| `DirectoryNotFoundException` on save | Call `Directory.CreateDirectory` first |

---

## Resources

- [Zip files with the Syncfusion.Compression.Zip namespace](https://help.syncfusion.com/file-formats/xlsio/faq#how-to-zip-files-using-the-syncfusioncompressionzip-namespace)
- [API Reference](https://help.syncfusion.com/cr/file-formats)

---

## License

Syncfusion .NET Compression library requires a commercial license for production use. A [free community license](https://www.syncfusion.com/products/communitylicense) is available for qualifying organizations.
