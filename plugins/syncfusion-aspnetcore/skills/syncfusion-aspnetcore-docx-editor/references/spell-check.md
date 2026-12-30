# Spell Check

Enable real-time spelling verification in the Document Editor with multi-language support, custom dictionaries, and contextual correction suggestions.

## Enable Spell Check

Activate spell checking by setting `enableSpellChecker="true"` on the Document Editor component.

```cshtml
<ejs-documenteditorcontainer 
    id="container" 
    height="700px"
    serviceUrl="/api/DocumentEditor/"
    enableSpellCheck=true>
</ejs-documenteditorcontainer>

<script>
    var container;
    document.addEventListener('DOMContentLoaded', function () {
        container = document.getElementById('container').ej2_instances[0];
        container.documentEditor.spellChecker.languageID = 1033;
        container.documentEditor.spellChecker.removeUnderline = false;
        container.documentEditor.spellChecker.allowSpellCheckAndSuggestion = true;
    });
</script>
```

**Placeholders**
- `https://localhost:5001/api/documenteditor/` → Replace with `{serviceUrl}`

## Control Underline Display

Show or hide the red squiggly underline that indicates misspelled words.

```javascript
documentEditor.spellChecker.removeUnderline = false; // Show underline
```

## Enable Suggestions

Enable correction suggestions when spell checking detects errors.

```javascript
documentEditor.spellChecker.allowSpellCheckAndSuggestion = true;
```

## Configure Language

Set the language for spell checking using Language Locale ID (LCID).

```javascript
documentEditor.spellChecker.languageID = 1033; // en-US
```

**Placeholders**
- `1033` → Replace with `{languageID}` (1033=en-US, 1036=fr-FR, 1031=de-DE)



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

Set up language dictionaries for spell checking:

1. **Create a Data folder** in your project root
2. **Get the Hunspell dictionaries yourself (manual step).** The [wooorm/dictionaries](https://github.com/wooorm/dictionaries) repository is an unofficial, community-maintained third-party source, not a Syncfusion source. The agent must not download these files. You download them manually and check them before use:
   - **.dic** – Valid words dictionary
   - **.aff** – Affix rules for word derivations
   - **customDict.dic** – (Optional) Personal dictionary for domain-specific terms

   Example: Download `en/index.dic` and `en/index.aff` for English spell checking.

   **Verify the SHA-256 checksums before use.** Record the SHA-256 value of each file you download (`index.dic`, `index.aff`, and `customDict.dic` if you use it). Before the server starts, compute each file's hash, for example `certutil -hashfile Data\index.dic SHA256` on Windows or `sha256sum Data/index.dic` on Linux or macOS, and compare it with the value you recorded. **If a file is missing or its SHA-256 does not match, stop and do not load it.**

3. **Create spellcheck.json** configuration file in the Data folder:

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

**Important:** Dictionary files must be copied to the output directory during build.

By default, .NET does **not** copy `.dic` and `.aff` files to the `bin` output directory during the build process. This causes the application to fail at runtime when attempting to locate these files.

To resolve this, add the following configuration to your project file (`.csproj`):

```xml
<ItemGroup>
  <None Update="Data\**\*">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

This ensures all files in the `Data` folder are copied to the output directory and remain up-to-date when the source files change. Change only this item in `.csproj`: show the diff to the user before writing it, and if the project already has a `Data` copy rule, keep the user's existing values and do not overwrite them.


**Step 4: Add Spell Check Controller** 

Create a controller file named **DocumentEditorController.cs** in the Controllers folder:

1. Apply the route attribute `[Route("api/[controller]")]` to the class (automatically maps to `api/documenteditor`)
2. Implement the `SpellCheck` and `SpellCheckByPage` endpoints below
3. Avoid adding unnecessary code

The spell checker implementation is provided in `Syncfusion.EJ2.SpellChecker`. Import the required namespace before implementing the endpoints. Inject `ILogger<DocumentEditorController>` through the controller constructor and keep it in `_logger`. Each endpoint logs the exception before it returns the empty response, which keeps the same JSON shape so the client does not break. The former wildcard policy name is replaced by `SpellCheckCors`, a named policy that uses only the origins set in configuration (see Step 5):

```csharp
using Newtonsoft.Json;
using Syncfusion.EJ2.SpellChecker;

        [AcceptVerbs("Post")]  
        [HttpPost]  
        [EnableCors("SpellCheckCors")]  
        [Route("SpellCheck")]  
        public string SpellCheck([FromBody] SpellCheckJsonData spellChecker) 
        {  
            try  
            {  
                SpellChecker spellCheck = new SpellChecker();  
                spellCheck.GetSuggestions(spellChecker.LanguageID, spellChecker.TexttoCheck, spellChecker.CheckSpelling, spellChecker.CheckSuggestion, spellChecker.AddWord);  
                return Newtonsoft.Json.JsonConvert.SerializeObject(spellCheck);  
            }  
            catch (Exception ex)  
            {  
                _logger.LogError(ex, "Spell check failed.");  
                return "{\"SpellCollection\":[],\"HasSpellingError\":false,\"Suggestions\":null}";  
            }  
        }

        [AcceptVerbs("Post")]  
        [HttpPost]  
        [EnableCors("SpellCheckCors")]  
        [Route("SpellCheckByPage")]  
        public string SpellCheckByPage([FromBody] SpellCheckJsonData spellChecker)  
        {  
            try  
            {  
                SpellChecker spellCheck = new SpellChecker();  
                spellCheck.CheckSpelling(spellChecker.LanguageID, spellChecker.TexttoCheck);
                return Newtonsoft.Json.JsonConvert.SerializeObject(spellCheck);  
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

```

**Step 5: Configure Program.cs**

Initialize spell check dictionaries at application startup. Change only the spell-check lines shown below. Show the diff to the user and wait for approval before writing it. If `Program.cs` already has the same setting (a CORS policy, a memory cache, or a compression option), keep the user's existing values and do not overwrite them.

```csharp
using Syncfusion.EJ2.SpellChecker;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddMemoryCache();

// Allow only the application's own host. Replace the placeholder with that origin in appsettings.json
// under "SpellCheck:AllowedOrigins". The origin must be your application's own host, never a wildcard.
builder.Services.AddCors(options =>
{
    options.AddPolicy("SpellCheckCors", policy =>
    {
        policy.WithOrigins(builder.Configuration.GetSection("SpellCheck:AllowedOrigins").Get<string[]>() ?? new[] { "https://your-app.example.com" })
              .WithMethods("POST")
              .WithHeaders("Content-Type");
    });
});



var app = builder.Build();

// Initialize dictionaries at startup for optimal performance
var env = app.Environment;
var logger = app.Logger;
string dataRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "Data"));

if (Directory.Exists(dataRoot))
{
    var spellDictCollection = new List<DictionaryData>();
    string dictionaryPath = ResolveDataPath(dataRoot, "index.dic", logger);
    string affixPath = ResolveDataPath(dataRoot, "index.aff", logger);
    string personalDictPath = ResolveDataPath(dataRoot, "customDict.dic", logger) ?? string.Empty;

    // Skip the dictionary if a path is rejected or the file is missing.
    if (dictionaryPath != null && affixPath != null && File.Exists(dictionaryPath) && File.Exists(affixPath))
    {
        spellDictCollection.Add(
            new DictionaryData(
                1033,
                dictionaryPath,
                affixPath
            )
        );

        SpellChecker.InitializeDictionaries(spellDictCollection, personalDictPath, 2);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseRouting();                  

app.UseCors("SpellCheckCors");    

app.UseAuthorization();            

app.MapControllers();   

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();

// Keeps every configured path under the Data folder. Rejects rooted paths and "../" escapes,
// logs a warning, and returns null so the caller skips that dictionary.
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

The API server will start at `https://localhost:5001` (or your configured port).
