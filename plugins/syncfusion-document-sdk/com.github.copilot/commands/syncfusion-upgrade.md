---
description: Upgrade Syncfusion packages in this project to a newer version with the syncfusion-document-sdk plugin
argument-hint: "[target version]"
---

Upgrade the Syncfusion Document SDK packages in this project. Target version: $ARGUMENTS (use the latest stable version if none is given).

1. List the installed Syncfusion packages and their versions.
2. Use the Syncfusion MCP server (https://mcp.syncfusion.com/mcp) and the skills in this plugin to find the breaking changes between the installed and target versions.
3. Keep every Syncfusion package on the same version. For npm, match the major version. For NuGet, use one exact version.
4. Change versions with the project's package manager (`npm install`, `dotnet add package`, `flutter pub add`). Do not edit `package.json`, `*.csproj` or `pubspec.yaml` by hand.
5. Apply the code changes the breaking changes require, then build the project.
6. Report the old and new versions, the changes you made and anything the user must check. Never create, print or commit a license key.
