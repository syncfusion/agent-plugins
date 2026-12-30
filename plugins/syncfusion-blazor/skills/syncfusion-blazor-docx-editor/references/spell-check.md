# Spell Check

Enable real-time spelling verification in the Document Editor with multi-language support, custom dictionaries, and contextual correction suggestions.

## Enable Spell Check

Activate spell checking by setting `EnableSpellCheck="true"` and configuring the server endpoint.

```csharp
<SfDocumentEditorContainer @ref="container" 
    Width="85%" 
    Height="590px" 
    ServiceUrl="https://localhost:5001/api/documenteditor/" 
    EnableSpellCheck="true" 
    EnableToolbar="true">
    <DocumentEditorContainerEvents Created="OnCreated"></DocumentEditorContainerEvents>
</SfDocumentEditorContainer>

@code {
    SfDocumentEditorContainer container;

    public async void OnCreated(object args)
    {
        var spellchecker = container.DocumentEditor.SpellChecker;
        // Configure spell check settings after component creation
        spellchecker.SetLanguageIDAsync(1033);
        spellchecker.SetRemoveUnderlineAsync(false);
        spellchecker.SetAllowSpellCheckAndSuggestionAsync(true);
    }
}
```

**Placeholders**
- `https://localhost:5001/api/documenteditor/` → Replace with `{serviceUrl}`

## Configure Language

Set the language for spell checking using Language Locale ID (LCID).

```csharp
await spellChecker.SetLanguageIDAsync(1033); // en-US
```

**Placeholders**
- `1033` → Replace with `{languageID}` (1033=en-US, 1036=fr-FR, 1031=de-DE)

## Control Underline Display

Show or hide the red squiggly underline that indicates misspelled words.

```csharp
await spellChecker.SetRemoveUnderlineAsync(false); // Show underline
```

## Enable Suggestions

Enable correction suggestions when spell checking detects errors.

```csharp
await spellChecker.SetAllowSpellCheckAndSuggestionAsync(true);
```

## Context Menu Actions

Right-click any misspelled word to access these options:
- **Suggestions** – Select a recommended spelling correction
- **Add to Dictionary** – Add the word permanently to the user's dictionary
- **Ignore Once** – Skip this instance without dictionary changes
- **Ignore All** – Skip all instances of this word in the current session
- **Spelling** – Open the spell check dialog for comprehensive review

## Server Architecture

The Document Editor client communicates with an ASP.NET Core Web API backend that hosts Syncfusion SpellChecker with Hunspell dictionaries. The server manages multi-language support, custom dictionaries, and performance optimization through dictionary caching.

### Server Endpoints

- **POST `/api/documenteditor/SpellCheck`** – Returns spelling errors and suggestions for text
- **POST `/api/documenteditor/SpellCheckByPage`** – Performs incremental page-by-page spell checking for optimized performance

### Server Setup

**Step 1: Create ASP.NET Core Web API Project**

```bash
dotnet new webapi -n SpellCheckServer
cd SpellCheckServer
```

**Step 2: Install Required NuGet Packages**

```bash
dotnet add package Syncfusion.EJ2.SpellChecker.AspNet.Core
dotnet add package Syncfusion.EJ2.WordEditor.AspNet.Core
dotnet add package Newtonsoft.Json
```

**Step 3: Configure Dictionary Files**

Create a `Data` folder in the project root. The [wooorm/dictionaries](https://github.com/wooorm/dictionaries) repository is an unofficial, community-maintained third-party source, not a Syncfusion source. The agent must not download these files. You download them manually (manual user step) and check them before use:
- `en/index.dic` – Valid words dictionary
- `en/index.aff` – Affix rules for word variations
- (Optional) `customDict.dic` – Personal dictionary for domain-specific terms

**Verify the SHA-256 checksums before use.** Record the SHA-256 value of each file you download (`index.dic`, `index.aff`, and `customDict.dic` if you use it). Before the server starts, compute each file's hash, for example `certutil -hashfile Data\index.dic SHA256` on Windows or `sha256sum Data/index.dic` on Linux or macOS, and compare it with the value you recorded. **If a file is missing or its SHA-256 does not match, stop and do not load it.**

Create `Data/spellcheck.json` configuration:

```json
[
  {
    "LanguadeID": 1033,
    "DictionaryPath": "index.dic",
    "AffixPath": "index.aff",
    "PersonalDictPath": "customDict.dic"
  }
]
```

Ensure dictionary files copy to output directory. Add to `.csproj`:

```xml
<ItemGroup>
  <None Update="Data\**\*">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

Change only this item in `.csproj`: show the diff to the user and wait for approval before writing it. If the project already has a `Data` copy rule, keep the user's existing values and do not overwrite them.

**Step 4: Create Spell Check Controller**

Create `Controllers/DocumentEditorController.cs`:

```csharp
using Newtonsoft.Json;
using Syncfusion.EJ2.SpellChecker;
using Microsoft.AspNetCore.Cors;

[Route("api/[controller]")]
[ApiController]
[EnableCors("SpellCheckCors")]
public class DocumentEditorController : ControllerBase
{
    private readonly ILogger<DocumentEditorController> _logger;

    public DocumentEditorController(ILogger<DocumentEditorController> logger)
    {
        _logger = logger;
    }

    [HttpPost("SpellCheck")]
    public string SpellCheck([FromBody] SpellCheckJsonData spellCheckData)
    {
        try
        {
            SpellChecker spellCheck = new SpellChecker();
            spellCheck.GetSuggestions(
                spellCheckData.LanguageID,
                spellCheckData.TexttoCheck,
                spellCheckData.CheckSpelling,
                spellCheckData.CheckSuggestion,
                spellCheckData.AddWord
            );
            return JsonConvert.SerializeObject(spellCheck);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Spell check failed.");
            return "{\"SpellCollection\":[],\"HasSpellingError\":false,\"Suggestions\":null}";
        }
    }

    [HttpPost("SpellCheckByPage")]
    public string SpellCheckByPage([FromBody] SpellCheckJsonData spellCheckData)
    {
        try
        {
            SpellChecker spellCheck = new SpellChecker();
            spellCheck.CheckSpelling(spellCheckData.LanguageID, spellCheckData.TexttoCheck);
            return JsonConvert.SerializeObject(spellCheck);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Spell check by page failed.");
            return "{\"SpellCollection\":[],\"HasSpellingError\":false,\"Suggestions\":null}";
        }
    }

    public class SpellCheckJsonData
    {
        public int LanguageID { get; set; }
        public string TexttoCheck { get; set; }
        public bool CheckSpelling { get; set; }
        public bool CheckSuggestion { get; set; }
        public bool AddWord { get; set; }
    }
}
```

**Step 5: Configure Program.cs**

Initialize spell check dictionaries at application startup. Change only the spell-check lines shown below. Show the diff to the user and wait for approval before writing it. If `Program.cs` already has the same setting (a CORS policy, a memory cache, or a compression option), keep the user's existing values and do not overwrite them.

```csharp
using Newtonsoft.Json;
using Syncfusion.EJ2.SpellChecker;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddMemoryCache();
// Allow only the application's own host. Set "SpellCheck:AllowedOrigins" in appsettings.json.
// The origin must be your application's own host, never a wildcard.
builder.Services.AddCors(options =>
{
    options.AddPolicy("SpellCheckCors", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("SpellCheck:AllowedOrigins").Get<string[]>() ?? new[] { "https://your-app.example.com" })
              .WithMethods("POST")
              .WithHeaders("Content-Type");
    });
});
builder.Services.AddResponseCompression();

var app = builder.Build();

// Initialize dictionaries at startup for optimal performance
var env = app.Environment;
var logger = app.Logger;
string dataRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "Data"));
string jsonPath = ResolveDataPath(dataRoot, "spellcheck.json", logger);

if (jsonPath != null && File.Exists(jsonPath))
{
    var jsonContent = File.ReadAllText(jsonPath);
    var spellChecks = JsonConvert.DeserializeObject<List<DictionaryData>>(jsonContent);
    var spellDictCollection = new List<DictionaryData>();
    string personalDictPath = string.Empty;

    foreach (var check in spellChecks)
    {
        string dictionaryPath = ResolveDataPath(dataRoot, check.DictionaryPath, logger);
        string affixPath = ResolveDataPath(dataRoot, check.AffixPath, logger);
        if (dictionaryPath == null || affixPath == null) { continue; }
        spellDictCollection.Add(new DictionaryData(check.LanguageID, dictionaryPath, affixPath));
        personalDictPath = ResolveDataPath(dataRoot, check.PersonalDictPath, logger) ?? string.Empty;
    }

    SpellChecker.InitializeDictionaries(spellDictCollection, personalDictPath, 2);
}

app.UseCors("SpellCheckCors");
app.UseAuthorization();
app.MapControllers();
app.Run();

// Keeps every configured path under the Data folder. Rejects rooted paths and "../" escapes.
static string ResolveDataPath(string dataRoot, string relativePath, ILogger logger)
{
    string fullPath = Path.GetFullPath(Path.Combine(dataRoot, relativePath));
    if (fullPath != dataRoot && !fullPath.StartsWith(dataRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
    {
        logger.LogWarning("Rejected spell-check path outside the Data folder: {RelativePath}", relativePath);
        return null;
    }
    return fullPath;
}
```

**Step 6: Build and Run**

```bash
dotnet build
dotnet run
```

The API server will start at `https://localhost:5001` (or your configured port). Update the `ServiceUrl` in your Blazor client to match.

## File-Based Changes

- `Components/DocEditor.razor` → Add `SfDocumentEditorContainer` with spell check enabled
- `appsettings.json` → Configure server endpoint URL and `SpellCheck:AllowedOrigins`
- Backend `Program.cs` → Initialize spell check dictionaries at startup
- Backend `Controllers/DocumentEditorController.cs` → Add spell check endpoints
