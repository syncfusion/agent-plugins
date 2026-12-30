---
name: syncfusion-dotnet-zip
description: Create, read, extract, update, and password-protect ZIP archives in .NET with the Syncfusion Compression library (Syncfusion.Compression.Zip). Use this skill when the user mentions Syncfusion ZIP or Compression, ZipArchive or ZipArchiveItem from Syncfusion, zipping files or folders, unzipping, adding or removing zip entries, ZipCrypto or AES zip passwords, or running a CSX script that produces or edits a .zip file.
metadata:
  author: Syncfusion Inc
  version: "36.1.28"
---

# ZIP Archive Processing

## Overview

Create, read, and modify ZIP archives using the Syncfusion Compression library.
This skill supports two operational modes — generating C# code for the user's project or executing tasks directly through a CSX script.

## Key Capabilities

- **Create:** add files, streams, and folder trees; save to a file or a stream
- **Read & Extract:** open from a file or a stream, list entries, read entry data, extract safely
- **Modify:** add, replace, remove, and merge entries
- **Security:** ZipCrypto and AES-128/192/256 password protection, per-entry ZipCrypto passwords
- **Compression control:** compression levels, stored (uncompressed) entries

Not covered: GZip, raw Deflate or zlib streams, TAR, 7z, RAR, and Office document signing (see the Excel skill).

## Prerequisites

- .NET SDK 8+ and `dotnet-script`: `dotnet tool install -g dotnet-script`
- Syncfusion License: https://www.syncfusion.com/products/communitylicense

## Quick Start Examples

### Example 1: Generate Code (Mode 1)
**User:** "Show me how to zip a folder with Syncfusion"

**Result:** C# code snippet displayed (no files created)

### Example 2: Execute Task (Mode 2)
**User:** "Zip the files in data/ into output/data.zip"

**Result:** Physical file created at specified path

## Two Modes — Choose Based on User Intent

Before choosing a mode, infer what the user wants to accomplish:

### Mode 1: Generate C# Code for the User's Project *(default)*

Use this mode when the user wants to view, write, review, refactor, or modify C# code related to ZIP archives.

**Trigger keywords:** "show me how", "how to", "how do I", "provide code", "example", "sample", "code snippet", "Program.cs", "generate code for", "add to project", "ASP.NET", "Blazor", "WPF", "WinForms", "MAUI", "console app"

**Workflow:**

#### Step 1 — Detect the Application Type and Suggest the Correct NuGet Package

- Inspect the workspace project files (`.csproj`, `web.config`, `Program.cs`, etc.) and use the detection signals table in `references/nuget-packages.md` to identify the application type.
- Tell the user which package to install **before** generating any code.

#### Step 2 — Generate Code from Reference Files Only

Do NOT invent, guess, or suggest any API, method, property, class, or namespace not present in the reference files.

- Read the relevant `references/*.md` file(s) for the requested feature
- Build C# code **strictly** from the APIs and snippets found in those files
- Do **not** create or run any `.csx` script

---

### Mode 2: Execute via CSX Script *(does not modify project files)*

Use this mode only when the user explicitly requests execution or a produced output (such as a `.zip` file or extracted files).

**Trigger keywords:** "create a zip", "zip these files", "unzip", "extract", "add to the zip", "remove from the zip", "password protect this zip", "run a csx script", "without modifying my project", or when the user provides a file path (e.g., `output/archive.zip`).

**Workflow:**

#### Step 1 — Create Temp CSX Script

- Start with `references/template.csx` as the base
- Create at: `{skill-root}/syncfusion-dotnet-zip/scripts/temp-{uniqueId}.csx` (e.g., `skill-root` = `.codestudio/skills`)
- Use a random GUID for a unique filename; never create it in the workspace root

#### Step 2 — Build Script from Reference Files

- Do NOT invent APIs/methods not in reference files
- Put the statements from the snippet inside the template's `try` block; keep all `using` lines at the top of the script
- Replace all paths and passwords. Do not write a user's password into a file that stays on disk

#### Step 3 — Execute Script

- The template leaves package versions unpinned, like the other .NET skills. This skill was tested with 36.1.30. If restore picks another build (for example from a private feed), pin it in the temporary script: `#r "nuget: Syncfusion.Compression.Net.Core, 36.1.30"`
- Run from the workspace root: `dotnet script {skill-root}/syncfusion-dotnet-zip/scripts/temp-{uniqueId}.csx`
- Verify successful execution and capture any errors

#### Step 4 — Clean Up and Report

- Delete the temp `.csx` file after execution, whether it succeeded or not
- Report SUCCESS/ERROR with output path(s) and any error messages with fixes

---

## Code References

| File | Contents |
|---|---|
| [references/nuget-packages.md](references/nuget-packages.md) | Package per application type |
| [references/template.csx](references/template.csx) | Base CSX script structure (Mode 2 only) |
| [references/create-archive.md](references/create-archive.md) | Add files, streams, folders; save to file or stream |
| [references/read-extract.md](references/read-extract.md) | Open, list, read, and safely extract |
| [references/modify-archive.md](references/modify-archive.md) | Add, replace, remove, merge entries |
| [references/encryption.md](references/encryption.md) | ZipCrypto, AES, passwords, remove protection |
| [references/compression-levels.md](references/compression-levels.md) | Compression levels and stored entries |

## Critical Rules

These reflect the tested behavior of version 36.1.30. Breaking them produces wrong output, often without an error.

1. **AES needs a specific way of adding entries.** `AddFile` and `AddItem(name, ...)` force ZipCrypto, so `Protect(password, EncryptionAlgorithm.AES256)` silently writes ZipCrypto. For AES, add every entry with `AddItem(new ZipArchiveItem(...))`. See [references/encryption.md](references/encryption.md).
2. **Set `CheckCrc = false` before opening an AES archive.** Otherwise many valid AES archives fail with `Wrong Crc value`.
3. **Set `DataStream.Position = 0` before reading an entry.** Some entries are positioned at the end.
4. **Validate entry names before extracting.** Names come from the archive and can contain `..` or absolute paths. Use the extraction snippet as written.
5. **Create the output folder yourself** with `Directory.CreateDirectory`. `Save(path, true)` does not create it.
6. **`AddFile` stores only the file name.** Use `AddItem` with a relative name to keep a folder structure.
7. **`FileAttributes` depends on the package.** `Net.Core` / `NET`: add `using FileAttributes = Syncfusion.Compression.FileAttributes;` to avoid a clash with `System.IO`. .NET Framework (`Base`): omit that line and use `System.IO.FileAttributes`.

## Limitations

- No ZIP64: at most 65,535 entries, and sizes and offsets must stay below 2 GB. Exceeding the entry count writes a corrupt archive without an error. Entries are held in memory.
- On the `Net.Core` / `NET` packages, new entries get the save time, not the source file's time.
- Opening and re-saving corrupts entry times (wrong time of day, shifted by the UTC offset) and removes the archive and entry comments.
- Extraction is not atomic; entries written before a rejected one stay on disk.
- Use ASCII entry names in password-protected archives; non-ASCII names are garbled when read back.
- Non-ASCII names in archives from tools that do not set the ZIP UTF-8 flag may be decoded incorrectly.
- In AES archives, do not add empty files; other tools such as 7-Zip then reject the archive.
- AES uses one password for the whole archive. Per-entry passwords are ZipCrypto only.

## Rules

- Output files go in `./output/` unless the user gives a path
- Prefer AES-256 when the user needs real protection; ZipCrypto is weak, but opens in more tools
- Temp `.csx` scripts must be created inside `{skill-root}/syncfusion-dotnet-zip/scripts/`
- Never leave temp `.csx` files after execution
