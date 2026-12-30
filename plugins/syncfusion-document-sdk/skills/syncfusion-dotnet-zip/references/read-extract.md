# Reading and Extracting ZIP Archives

> .NET Framework (`Syncfusion.Compression.Base`): delete the `using FileAttributes = ...` line; that package uses `System.IO.FileAttributes`.

For password-protected archives see [encryption.md](encryption.md).

`Open` loads the whole archive into memory, so the source file or stream can be closed afterwards. It does not close a stream passed to it, even with `closeStream: true`.

## List entries

```csharp
using System;
using Syncfusion.Compression.Zip;

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");
    Console.WriteLine($"Entries: {archive.Count}");

    foreach (ZipArchiveItem item in archive.Items)
    {
        Console.WriteLine($"{item.ItemName}  {item.OriginalSize} bytes  ({item.CompressedSize} compressed)");
    }
}
```

## Read one entry

The indexer returns `null` when the name is not found. Names use `/` and are matched ignoring case. A name starting with `customxml` (any casing) is read back as `customXml...`.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");

    ZipArchiveItem item = archive["docs/readme.txt"];
    if (item == null)
        throw new FileNotFoundException("Entry not found in the archive.");

    Stream data = item.DataStream;
    data.Position = 0;

    // Do not dispose the reader: the archive owns the stream.
    string text = new StreamReader(data).ReadToEnd();
    Console.WriteLine(text);
}
```

## Extract all entries safely

Entry names are untrusted input. This rejects names that would write outside the target folder ("zip slip"). Keep the check.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

string root = Path.GetFullPath("output/extracted") + Path.DirectorySeparatorChar;
Directory.CreateDirectory(root);

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");

    foreach (ZipArchiveItem item in archive.Items)
    {
        string target = Path.GetFullPath(Path.Combine(root, item.ItemName));

        if (!target.StartsWith(root, StringComparison.Ordinal) || item.ItemName.Contains(":"))
            throw new InvalidDataException($"Unsafe entry name: {item.ItemName}");

        bool isFolder = item.ItemName.EndsWith("/")
            || (item.ExternalAttributes & FileAttributes.Directory) != 0;

        if (isFolder)
        {
            Directory.CreateDirectory(target);
            continue;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(target));

        using (FileStream output = File.Create(target))
        {
            Stream data = item.DataStream;
            data.Position = 0;
            data.CopyTo(output);
        }
    }
}
```

Existing files are overwritten. **Extraction is not atomic:** when an entry is rejected or fails, the files written before it stay on disk. If that matters, extract into a new, empty folder and delete it on any exception.

## Limit size and entry count (untrusted archives)

Run this check before the extraction above. `OriginalSize` is only what the archive declares, so the check counts the bytes actually decompressed. `OptimizedDecompress = true` streams the data instead of inflating it all into memory. A declared size of 0 on a non-empty entry would bypass that, so it is rejected.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

const long MaxArchiveBytes = 50L * 1024 * 1024;
const int MaxEntries = 1000;
const long MaxTotalBytes = 200L * 1024 * 1024;

// Open loads the whole archive into memory, so check the file size first
if (new FileInfo("input/archive.zip").Length > MaxArchiveBytes)
    throw new InvalidDataException("Archive is too large.");

using (ZipArchive archive = new ZipArchive())
{
    archive.Open("input/archive.zip");

    if (archive.Count > MaxEntries)
        throw new InvalidDataException("Too many entries.");

    long total = 0;
    byte[] buffer = new byte[81920];

    foreach (ZipArchiveItem item in archive.Items)
    {
        if (item.OriginalSize == 0 && item.CompressedSize > 2)
            throw new InvalidDataException($"False size for entry: {item.ItemName}");

        item.OptimizedDecompress = true;
        Stream data = item.DataStream;
        if (data.CanSeek) data.Position = 0;

        int read;
        while ((read = data.Read(buffer, 0, buffer.Length)) > 0)
        {
            total += read;
            if (total > MaxTotalBytes)
                throw new InvalidDataException("Uncompressed data is too large.");
        }
    }
}
```

For password-protected archives, open with the password as shown in [encryption.md](encryption.md). The extraction snippet opens the archive again, which is required because a streamed entry can be read only once.

## Open from a stream and handle errors

The stream must be readable and seekable. Copy a non-seekable stream into a `MemoryStream` first.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

try
{
    using (FileStream input = File.OpenRead("input/archive.zip"))
    using (ZipArchive archive = new ZipArchive())
    {
        archive.Open(input, false);
        Console.WriteLine($"Entries: {archive.Count}");
    }
}
catch (ZipException ex)
{
    Console.WriteLine($"Not a valid ZIP file: {ex.Message}");
}
catch (FileNotFoundException ex)
{
    Console.WriteLine(ex.Message);
}
```

A damaged or hostile archive can also raise other exception types; catch `Exception` at the boundary when processing uploads.

`CheckCrc` is `true` by default and reports `Wrong Crc value` for a compressed entry whose data does not match. Stored (uncompressed) entries are not CRC-checked.
