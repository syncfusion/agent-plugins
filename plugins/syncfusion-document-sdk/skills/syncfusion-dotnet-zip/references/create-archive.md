# Creating ZIP Archives

> .NET Framework (`Syncfusion.Compression.Base`): delete the `using FileAttributes = ...` line; that package uses `System.IO.FileAttributes`.

## Add files

`AddFile` stores the file under its name only (no folder path). Two files with the same name cannot both be added this way.

```csharp
using System.IO;
using Syncfusion.Compression.Zip;

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.AddFile("data/report.txt");
    archive.AddFile("data/summary.csv");
    archive.Save("output/files.zip");
}
```

## Add text or stream content

`AddItem(name, stream, controlStream, attributes)`: pass `controlStream: true` to let the archive dispose the stream. A duplicate name throws `ArgumentOutOfRangeException`.

```csharp
using System.IO;
using System.Text;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    MemoryStream content = new MemoryStream(Encoding.UTF8.GetBytes("Hello from memory"));
    archive.AddItem("notes/hello.txt", content, true, FileAttributes.Normal);
    archive.Save("output/content.zip");
}
```

## Zip a folder, keeping subfolders

```csharp
using System.IO;
using System.Linq;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

string sourceFolder = Path.GetFullPath("data");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    foreach (string file in Directory.EnumerateFiles(sourceFolder, "*", SearchOption.AllDirectories))
    {
        string entryName = file.Substring(sourceFolder.Length + 1).Replace('\\', '/');
        archive.AddItem(entryName, File.OpenRead(file), true, FileAttributes.Normal);
    }

    // Files imply their folders; only empty folders need their own entry
    foreach (string folder in Directory.EnumerateDirectories(sourceFolder, "*", SearchOption.AllDirectories))
    {
        if (Directory.EnumerateFileSystemEntries(folder).Any())
            continue;

        string entryName = folder.Substring(sourceFolder.Length + 1).Replace('\\', '/') + "/";
        archive.AddItem(entryName, null, false, FileAttributes.Directory);
    }

    archive.Save("output/folder.zip");
}
```

Keep the output zip outside the source folder.

## Save to a stream (web download)

`Save(stream, closeStream)` writes from the start of a seekable stream, so use a new, empty stream. Rewind it before returning it.

```csharp
using System.IO;
using Syncfusion.Compression.Zip;

MemoryStream result = new MemoryStream();

using (ZipArchive archive = new ZipArchive())
{
    archive.AddFile("data/report.txt");
    archive.Save(result, false);
}

result.Position = 0;
// ASP.NET Core: return File(result, "application/zip", "report.zip");

Directory.CreateDirectory("output");
File.WriteAllBytes("output/stream.zip", result.ToArray());
```

## Add a directory entry from disk (.NET Framework only)

`AddDirectory` exists only in `Syncfusion.Compression.Base`. It adds the folder entry, **not** the files inside it.

```csharp
// .NET Framework (Syncfusion.Compression.Base) only
using System.IO;
using Syncfusion.Compression.Zip;

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.AddDirectory("data");
    archive.AddFile("data/report.txt");
    archive.Save("output/directory.zip");
}
```
