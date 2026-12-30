# Syncfusion Agent Plugins

Plugins that help AI coding agents build with Syncfusion components. Each plugin connects your agent to the Syncfusion MCP server and adds skills for one platform.

| Plugin | Skills |
| --- | --- |
| [`syncfusion-react`](plugins/syncfusion-react) | React components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-angular`](plugins/syncfusion-angular) | Angular components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-vue`](plugins/syncfusion-vue) | Vue components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-javascript`](plugins/syncfusion-javascript) | JavaScript controls; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-blazor`](plugins/syncfusion-blazor) | Blazor components; PDF Viewer, Smart PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-aspnetcore`](plugins/syncfusion-aspnetcore) | ASP.NET Core components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-aspnetmvc`](plugins/syncfusion-aspnetmvc) | ASP.NET MVC components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-maui`](plugins/syncfusion-maui) | MAUI components; PDF Viewer |
| [`syncfusion-wpf`](plugins/syncfusion-wpf) | WPF components; PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-winforms`](plugins/syncfusion-winforms) | WinForms components; PDF Viewer, Spreadsheet Editor |
| [`syncfusion-winui`](plugins/syncfusion-winui) | WinUI components |
| [`syncfusion-uwp`](plugins/syncfusion-uwp) | PDF Viewer, DOCX Editor, Spreadsheet Editor |
| [`syncfusion-document-sdk`](plugins/syncfusion-document-sdk) | Document SDK (17 skills) |

Every plugin also has the commands `/syncfusion-setup` and `/syncfusion-upgrade`, for clients that support plugin commands. Setup checks the project's platform and suggests the matching plugin.

## Install

Choose the plugin for your platform. These examples use React.

**Claude Code**

```
/plugin marketplace add syncfusion/agent-plugins
/plugin install syncfusion-react@syncfusion
```

**GitHub Copilot CLI**

```
copilot plugin marketplace add syncfusion/agent-plugins
copilot plugin install syncfusion-react@syncfusion
```

**Codex**

```
codex plugin marketplace add syncfusion/agent-plugins
```

Then install `syncfusion-react` from Codex's plugin list.

**Gemini CLI**

```
gemini extensions install https://github.com/syncfusion/agent-plugins --ref syncfusion-react-v<version>
```

The [releases page](https://github.com/syncfusion/agent-plugins/releases) lists the versions. Gemini CLI does not offer updates for an extension pinned to a tag. To update, uninstall it and install the new tag.

For other clients, see the README of your plugin.

## Set up

Your client asks you to sign in to Syncfusion in the browser when it first uses the MCP server at <https://mcp.syncfusion.com/mcp>. In Claude Code, run `/syncfusion-setup` to set up a project and `/syncfusion-upgrade` to upgrade one.

To use a local server instead, see the README of your plugin.

## Contributing

The files in this repository are generated for each release, so changes made here are replaced by the next one. To report a problem, contact [Syncfusion support](https://support.syncfusion.com/).

## License

This plugin is free to use under the MIT License. Syncfusion components are licensed separately and need a valid license key.
