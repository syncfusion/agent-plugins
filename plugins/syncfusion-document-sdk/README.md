# syncfusion-document-sdk

Syncfusion Document SDK plugin for coding agents. It pairs the Syncfusion remote MCP endpoint with 17 skills from the Document SDK skill pack.

This plugin follows [Agent Plugins 1.0](https://agent-plugins.org/specification). The files under `.claude-plugin/`, `mcp.json` and `.mcp.json` are generated; do not edit them by hand.

## Requirements

- Network access to the MCP endpoint: `https://mcp.syncfusion.com/mcp`.
- An MCP client that supports Streamable HTTP.

## Install

Install steps depend on the client. Use the client's plugin directory or its plugin install command, and point it at `plugins/syncfusion-document-sdk` in [syncfusion/agent-plugins](https://github.com/syncfusion/agent-plugins).

| Client | Install |
| --- | --- |
| Claude Code | `/plugin marketplace add syncfusion/agent-plugins` then `/plugin install syncfusion-document-sdk@syncfusion` |
| VS Code with GitHub Copilot | Install syncfusion-document-sdk from the Agent Plugins directory or add the `plugins/syncfusion-document-sdk` folder as a plugin. |
| Cursor | Install syncfusion-document-sdk from the plugin directory or add the `plugins/syncfusion-document-sdk` folder as a plugin. |
| ChatGPT & Codex | Install syncfusion-document-sdk from the plugin directory or add the `plugins/syncfusion-document-sdk` folder as a plugin. |
| GitHub Copilot | Install syncfusion-document-sdk from the plugin directory. |
| Gemini CLI | `gemini extensions install https://github.com/syncfusion/agent-plugins --ref syncfusion-document-sdk-v36.1.32` |
| Kiro | Install syncfusion-document-sdk from the plugin directory. |
| Hermes Agent | Install syncfusion-document-sdk from the plugin directory. |
| OpenClaw | Install syncfusion-document-sdk from the plugin directory. |
| Grok Bot | Install syncfusion-document-sdk from the plugin directory. |
| NanoClaw | Install syncfusion-document-sdk from the plugin directory. |
| OpenHands | Install syncfusion-document-sdk from the plugin directory. |
| Google Antigravity | Install syncfusion-document-sdk from the plugin directory. |
| Perplexity Computer | Install syncfusion-document-sdk from the plugin directory. Check current client documentation for Streamable HTTP support. |

Client-specific commands and remote transport support change over time. Check the client's documentation for the current install flow and Streamable HTTP support.

## Optional: local MCP server

This plugin uses the hosted MCP server and starts no program on your computer. If your client cannot use the hosted server, you can add the local server `Syncfusion.DocumentSdk.MCP` yourself. It stays off until you add it.

It searches the Syncfusion documentation only, so the license tools of the hosted server are not available. It needs the .NET 10 SDK, internet access and an [MCP API key](https://www.syncfusion.com/account/api-key) saved in a file outside your project.

```json
{
  "mcpServers": {
    "syncfusion-local": {
      "command": "dnx",
      "args": [
        "Syncfusion.DocumentSdk.MCP@2.0.0",
        "--yes"
      ],
      "env": {
        "Syncfusion_API_Key_Path": "<full path of your key file>"
      }
    }
  }
}
```

Add this to your client's own MCP configuration, not to the plugin's files. Some clients use another key than `mcpServers`, such as `servers` in VS Code.

## Contents

- `plugin.json` and `mcp.json`: Agent Plugins 1.0 manifest and MCP server configuration.
- `skills/`: 17 skills.
- `commands/`: `/syncfusion-setup` and `/syncfusion-upgrade`. Copilot reads its copy in `com.github.copilot/commands/`.
- `.claude-plugin/plugin.json` and `.mcp.json`: generated Claude Code variant.
- `CHANGELOG.md`: changes in each version.

## License

This plugin is free to use under the MIT License. Syncfusion components are licensed separately and need a valid license key.

## Syncfusion component licensing

These skills are provided as educational resources for working with Syncfusion components. Syncfusion components require a valid license key. To acquire a license, you can quote a purchase at https://www.syncfusion.com/sales/pricing.
