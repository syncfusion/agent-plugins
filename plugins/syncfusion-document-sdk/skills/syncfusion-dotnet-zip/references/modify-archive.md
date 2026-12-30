# Modifying ZIP Archives

> .NET Framework (`Syncfusion.Compression.Base`): delete the `using FileAttributes = ...` line; that package uses `System.IO.FileAttributes`.

Open the archive, change the entries, and call `Save`. Saving to the same path you opened is supported.

**Re-saving loses metadata, without any error:**

- The archive comment and entry comments are removed.
- Entry times are corrupted: the date is normally kept, but the time of day comes out wrong and shifted by the machine's UTC offset (at UTC+5:30, `10:30:00` became `15:32:00`). Each further re-save changes it again, and the date can roll over.

If comments or times matter, make the change with .NET's `System.IO.Compression.ZipArchive` in `Update` mode instead (unprotected archives only; tested on .NET 8, where times and comments are kept).

These examples are for unprotected archives. For protected ones see [encryption.md](encryption.md): `AddFile` and `AddItem(name, ...)` switch the archive to ZipCrypto.

## Add, replace, and remove

- `UpdateItem(name, bytes)` throws `ArgumentOutOfRangeException` if the entry does not exist.
- `UpdateItem(name, stream, controlStream, attributes)` adds the entry if it does not exist.
- `RemoveItem(name)` does nothing if the entry does not exist.
- `Remove(Regex)` removes every matching entry.

```csharp
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");

    archive.AddFile("data/summary.csv");

    archive.UpdateItem("docs/readme.txt", Encoding.UTF8.GetBytes("Updated content"));

    MemoryStream version = new MemoryStream(Encoding.UTF8.GetBytes("2.0"));
    archive.UpdateItem("version.txt", version, true, FileAttributes.Normal);

    archive.RemoveItem("old/obsolete.txt");
    archive.Remove(new Regex(@"\.tmp$", RegexOptions.IgnoreCase));

    archive.Save("output/modified.zip");
}
```

## Find an entry

`Find` returns the zero-based index, or `-1`. It accepts a name or a `Regex`.

```csharp
using System;
using System.Text.RegularExpressions;
using Syncfusion.Compression.Zip;

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");

    int index = archive.Find(new Regex(@"\.txt$"));
    if (index >= 0)
    {
        Console.WriteLine(archive[index].ItemName);
        archive.RemoveAt(index);
    }
}
```

## Merge archives

Copy each entry's data into a new entry. Later archives replace entries with the same name.

```csharp
using System.IO;
using Syncfusion.Compression.Zip;

Directory.CreateDirectory("output");

using (ZipArchive merged = new ZipArchive())
{
    foreach (string path in new[] { "input/archive.zip", "input/other.zip" })
    {
        using (ZipArchive source = new ZipArchive())
        {
            source.Open(path);

            foreach (ZipArchiveItem item in source.Items)
            {
                MemoryStream copy = new MemoryStream();
                item.DataStream.Position = 0;
                item.DataStream.CopyTo(copy);

                merged.UpdateItem(item.ItemName, copy, true, item.ExternalAttributes);
            }
        }
    }

    merged.Save("output/merged.zip");
}
```

`Close()` clears an archive and makes it unusable; create a new `ZipArchive` to continue. `Dispose` (or `using`) is enough in normal code.
