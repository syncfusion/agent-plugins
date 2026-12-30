# Spell Check Configuration

Implement spell checking in the Document Editor with multi-language support, custom dictionaries, contextual suggestions, and user-friendly correction options.

## Enable Spell Check

Activate spell checking on the DocumentEditorContainer component.

```typescript
<ejs-documenteditorcontainer 
  #document_editor 
  serviceUrl="https://document.syncfusion.com/web-services/docx-editor/api/documenteditor/"
  [enableSpellCheck]="true" 
  [enableToolbar]="true" 
  (created)="onCreated()">
</ejs-documenteditorcontainer>
```

**Note:** Set `enableSpellCheck` property to `true`. Configure spell checker settings in the `created` event after the component initializes.

## Configure Spell Checker Settings

Customize spell checker behavior after component initialization through the `spellChecker` object.

### Language ID

Specify the language for spell checking using a language locale ID (LCID). Common values: `1033` (en-US), `1036` (fr-FR), `1031` (de-DE).

```typescript
this.container.documentEditor.spellChecker.languageID = 1033;
```

**Placeholders**
- `1033` → Replace with `{languageID}`

### Remove Underline

Hide the red squiggly underline that indicates misspelled words.

```typescript
this.container.documentEditor.spellChecker.removeUnderline = false;
```

**Placeholders**
- `false` → Replace with `{hideUnderline}`

### Allow Spell Check and Suggestion

Enable or disable correction suggestions for misspelled words.

```typescript
this.container.documentEditor.spellChecker.allowSpellCheckAndSuggestion = true;
```

**Note:** Default behavior provides both spell check and suggestions. Set to `false` to perform spell check only without suggestions.

### Enable Optimized Spell Check

Check only visible or modified pages incrementally instead of the entire document. This reduces server API calls and improves performance for large documents.

```typescript
this.container.documentEditor.spellChecker.enableOptimizedSpellCheck = true;
```


### Optimize Dictionary Performance

Pre-load dictionaries at application startup to eliminate runtime parsing overhead and support multiple languages in memory.

```csharp
List<DictionaryData> spellDictCollection = new List<DictionaryData>();
string personalDictPath = string.Empty;
int cacheCount = 2; // Hold 2 language dictionaries in memory

SpellChecker.InitializeDictionaries(spellDictCollection, personalDictPath, cacheCount);
```

**Placeholders**
- `2` → Replace with `{maxDictionariesToCache}`

**Note:** After initialization, use default `SpellChecker` constructor to leverage pre-loaded dictionaries and avoid reinitialization.

### Add Custom Words to Dictionary

Extend the dictionary by adding custom root words and their variations. This prevents domain-specific terms from being flagged as errors.

```csharp
SpellChecker spellChecker = new SpellChecker();
spellChecker.AddNewWord("en.dic", "en.aff", "construct",
    new string[] { "constructs", "reconstruct", "constructed", "constructive" });
```

**Placeholders**
- `"en.dic"` → Replace with `{dictionaryFile}`
- `"en.aff"` → Replace with `{affixFile}`
- `"construct"` → Replace with `{rootWord}`
- `["constructs", "reconstruct", ...]` → Replace with `{wordVariations}`

**Note:** Rules are generated automatically from the affix file. Custom words persist in the personal dictionary across sessions.


## Complete Setup Example

```typescript
import { Component, ViewChild, ViewEncapsulation } from '@angular/core';
import { ToolbarService, DocumentEditorContainerComponent } from '@syncfusion/ej2-angular-documenteditor';

@Component({
  selector: 'app-container',
  template: `<ejs-documenteditorcontainer 
    #document_editor 
    [enableSpellCheck]="true" 
    [enableToolbar]="true" 
    (created)="onCreated()">
  </ejs-documenteditorcontainer>`,
  encapsulation: ViewEncapsulation.None,
  providers: [ToolbarService]
})
export class AppComponent {
  @ViewChild('document_editor')
  public container?: DocumentEditorContainerComponent;

  public onCreated(): void {
    if (this.container) {
      this.container.documentEditor.spellChecker.languageID = 1033;
      this.container.documentEditor.spellChecker.removeUnderline = false;
      this.container.documentEditor.spellChecker.allowSpellCheckAndSuggestion = true;
    }
  }
}
```

## Context Menu Features

Right-click any misspelled word to access:
- **Suggestions** – Replace with a recommended spelling correction
- **Add to Dictionary** – Add the word permanently to prevent future errors
- **Ignore Once** – Skip this spelling error instance only
- **Ignore All** – Skip all instances of this word in the document
- **Spelling** – Open spell check dialog for comprehensive review

## Server-Side Configuration

### Setup ASP.NET Core Web API

**Step 1: Create a New ASP.NET Core Web API Project**

```bash
dotnet new webapi -n SpellCheckServer
cd SpellCheckServer
```

**Step 2: Install Required NuGet Packages**

```bash
dotnet add package Syncfusion.EJ2.WordEditor.AspNet.Core
dotnet add package Syncfusion.EJ2.SpellChecker.AspNet.Core
dotnet add package Newtonsoft.Json
```

**Step 3: Configure Dictionary Files**

1. Create a `Data` folder in project root
2. **Get the Hunspell dictionaries yourself (manual step).** The [wooorm/dictionaries](https://github.com/wooorm/dictionaries) repository is an unofficial, community-maintained third-party source, not a Syncfusion source. The agent must not download these files. You download them manually and check them before use:
   - **.dic** – Valid words dictionary
   - **.aff** – Affix rules for word derivations
   - **customDict.dic** – (Optional) Personal dictionary for domain-specific terms

   Example: Download `en/index.dic` and `en/index.aff` for English spell checking.

   **Verify the SHA-256 checksums before use.** Record the SHA-256 value of each file you download (`index.dic`, `index.aff`, and `customDict.dic` if you use it). Before the server starts, compute each file's hash, for example `certutil -hashfile Data\index.dic SHA256` on Windows or `sha256sum Data/index.dic` on Linux or macOS, and compare it with the value you recorded. **If a file is missing or its SHA-256 does not match, stop and do not load it.**

3. Create `Data/spellcheck.json`:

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

4. Update `.csproj` to copy dictionary files to output. Change only the `ItemGroup` shown below. Show the diff to the user and wait for approval before writing it. If the project already has a `Data` copy rule, keep the user's existing values and do not overwrite them:

```xml
<ItemGroup>
  <None Update="Data\**\*">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

**Step 4: Create DocumentEditorController**

Create `Controllers/DocumentEditorController.cs`:

```csharp
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Syncfusion.EJ2.SpellChecker;

namespace SpellCheckServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentEditorController : ControllerBase
    {
        private readonly ILogger<DocumentEditorController> _logger;

        public DocumentEditorController(ILogger<DocumentEditorController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        [Route("SpellCheck")]
        [EnableCors("SpellCheckCors")]
        public string SpellCheck([FromBody] SpellCheckJsonData spellChecker)
        {
            try
            {
                SpellChecker spellCheck = new SpellChecker();
                spellCheck.GetSuggestions(
                    spellChecker.LanguageID,
                    spellChecker.TexttoCheck,
                    spellChecker.CheckSpelling,
                    spellChecker.CheckSuggestion,
                    spellChecker.AddWord
                );
                return JsonConvert.SerializeObject(spellCheck);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Spell check failed.");
                return "{\"SpellCollection\":[],\"HasSpellingError\":false,\"Suggestions\":null}";
            }
        }

        [HttpPost]
        [Route("SpellCheckByPage")]
        [EnableCors("SpellCheckCors")]
        public string SpellCheckByPage([FromBody] SpellCheckJsonData spellChecker)
        {
            try
            {
                SpellChecker spellCheck = new SpellChecker();
                spellCheck.CheckSpelling(spellChecker.LanguageID, spellChecker.TexttoCheck);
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
}
```

**Step 5: Configure Program.cs**

Change only the spell-check lines shown below. Show the diff to the user and wait for approval before writing it. If `Program.cs` already has the same setting (a CORS policy, a memory cache, or a compression option), keep the user's existing values and do not overwrite them. Set `SpellCheck:AllowedOrigins` in `appsettings.json` to your application's own origin, never a wildcard.

```csharp
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Syncfusion.EJ2.SpellChecker;

var builder = WebApplication.CreateBuilder(args);
var env = builder.Environment;

// Add services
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

// Initialize spell checker dictionaries
var logger = app.Logger;
string dataRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "Data"));
string jsonFileName = ResolveDataPath(dataRoot, "spellcheck.json", logger);

if (jsonFileName != null && File.Exists(jsonFileName))
{
    string jsonContent = File.ReadAllText(jsonFileName);
    List<DictionaryData> dictionaries = JsonConvert.DeserializeObject<List<DictionaryData>>(jsonContent);
    List<DictionaryData> spellDictCollection = new();

    foreach (var dict in dictionaries)
    {
        string dictionaryFile = ResolveDataPath(dataRoot, dict.DictionaryPath, logger);
        string affixFile = ResolveDataPath(dataRoot, dict.AffixPath, logger);
        if (dictionaryFile == null || affixFile == null) { continue; }
        spellDictCollection.Add(new DictionaryData(dict.LanguadeID, dictionaryFile, affixFile));
    }

    string personalDictPath = ResolveDataPath(dataRoot, "customDict.dic", logger) ?? string.Empty;
    int cacheCount = 2;
    SpellChecker.InitializeDictionaries(spellDictCollection, personalDictPath, cacheCount);
}

app.UseCors("SpellCheckCors");
app.UseResponseCompression();
app.MapControllers();

app.Run();

// Keeps every configured path under the Data folder. Rooted paths or "../" that escape it are rejected.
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

**Note:** Default address is `http://localhost:5000`. Update your Angular client's service URL to match.
