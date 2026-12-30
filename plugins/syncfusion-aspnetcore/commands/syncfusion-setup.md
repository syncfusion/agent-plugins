---
description: Check that this project matches the syncfusion-aspnetcore plugin and finish the Syncfusion setup
---

Set up this project for Syncfusion ASP.NET Core.

1. Read the project manifests (`package.json`, `*.csproj`, `pubspec.yaml`) and name the platform you find.
2. If the platform is not ASP.NET Core, find the matching plugin in this table. If it is installed, continue with its skills. If not, suggest it and stop.

| Platform | Plugin |
| --- | --- |
| React | `syncfusion-react` |
| Angular | `syncfusion-angular` |
| Vue | `syncfusion-vue` |
| JavaScript | `syncfusion-javascript` |
| Blazor | `syncfusion-blazor` |
| ASP.NET Core | `syncfusion-aspnetcore` |
| ASP.NET MVC | `syncfusion-aspnetmvc` |
| MAUI | `syncfusion-maui` |
| WPF | `syncfusion-wpf` |
| WinForms | `syncfusion-winforms` |
| WinUI | `syncfusion-winui` |
| UWP | `syncfusion-uwp` |
| Document SDK | `syncfusion-document-sdk` |

3. Confirm the Syncfusion MCP server (https://mcp.syncfusion.com/mcp) is connected. If it is not, tell the user to enable it.
4. List the Syncfusion packages already in the project and their versions. npm packages must share one major version, and NuGet packages one exact version. If they differ, report it and change nothing. Do not install component packages during setup.
5. Check the license key. Syncfusion components need one. Never create, show, log or commit a key.
   - If the project already registers a key and no license warning appears, change nothing and continue with step 6.
   - If the MCP server offers the `get_license_key` tool, call it with the project's Syncfusion packages (main package first) and the installed version. It returns a one-time reference, never the key.
   - If the result has a reference, run the command that the result gives on the user's machine: `sf license activate --token <reference>` for npm packages or `sfdotnet license activate --token <reference>` for NuGet packages. The reference works once and expires after a few minutes. Ask the user before you install a missing command with `npm install -g @syncfusion/syncfusion-cli` or `dotnet tool install -g Syncfusion.DotNet.Cli`.
   - If the status is `trial_offered`, give the user the license agreement (EULA) link from the result and ask whether they accept it. Call `start_trial` only after they say yes. Never accept the terms for the user, and never pass `-y` to the command.
   - In every other case, such as no `get_license_key` tool, an error, no license found or a command without the `--token` option, point to https://www.syncfusion.com/account/claim-license-key for a key and https://www.syncfusion.com/sales/pricing for a license.
6. Use the skills in this plugin. Do not install Syncfusion skills with `npx skills add`; that adds a second copy to the project. If the project already has such copies, name them in the report and delete nothing.
7. End with a short report: platform, packages and versions, MCP status, license status and what the user still has to do.
