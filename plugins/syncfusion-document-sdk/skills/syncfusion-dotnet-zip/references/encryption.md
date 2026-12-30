# Password Protection

> .NET Framework (`Syncfusion.Compression.Base`): delete the `using FileAttributes = ...` line; that package uses `System.IO.FileAttributes`.

`EncryptionAlgorithm` values: `None`, `ZipCrypto`, `AES128`, `AES192`, `AES256`.

| | ZipCrypto | AES |
|---|---|---|
| Strength | Weak | Strong |
| Opens in Windows Explorer | Yes | May not; use a tool such as 7-Zip |
| Per-entry passwords | Yes | No |

Do not hard-code passwords in real applications; read them from configuration or user input. The snippets use `ZIP_PASSWORD` from the environment.

## Protect with AES

`AddFile` and `AddItem(name, ...)` mark the archive as ZipCrypto, and a later or earlier `Protect(..., AES256)` is **silently ignored**. Add every entry with `AddItem(new ZipArchiveItem(...))`, then call `Protect` before `Save`.

Use ASCII entry names, and do not add empty files.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    foreach (string file in new[] { "data/report.txt", "data/summary.csv" })
    {
        archive.AddItem(new ZipArchiveItem(archive, Path.GetFileName(file),
            File.OpenRead(file), true, FileAttributes.Normal));
    }

    archive.Protect(password, EncryptionAlgorithm.AES256);

    if (archive.EncryptionAlgorithm != EncryptionAlgorithm.AES256)
        throw new InvalidOperationException("AES was not applied.");

    archive.Save("output/aes.zip");
}
```

## Protect with ZipCrypto

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.AddFile("data/report.txt");
    archive.AddFile("data/summary.csv");
    archive.Protect(password, EncryptionAlgorithm.ZipCrypto);
    archive.Save("output/zipcrypto.zip");
}
```

## Different passwords per entry (ZipCrypto)

`AddFile(path, password)` and `AddItem(name, stream, controlStream, attributes, password)` set a password for one entry. Entries added without a password stay unencrypted, as long as `Protect` is not called.

```csharp
using System;
using System.IO;
using System.Text;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

string first = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
string second = Environment.GetEnvironmentVariable("ZIP_PASSWORD_2");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.AddFile("data/report.txt", first);

    MemoryStream secret = new MemoryStream(Encoding.UTF8.GetBytes("secret"));
    archive.AddItem("secret.txt", secret, true, FileAttributes.Normal, second);

    archive.Save("output/per-entry.zip");
}
```

To read them, subscribe to `OnZipArchiveItemPasswordNeeded` **before** `Open`:

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

using (ZipArchive archive = new ZipArchive())
{
    archive.OnZipArchiveItemPasswordNeeded += (sender, args) =>
        args.Password = Environment.GetEnvironmentVariable(
            args.FileName == "secret.txt" ? "ZIP_PASSWORD_2" : "ZIP_PASSWORD");

    archive.Open("output/per-entry.zip");

    foreach (ZipArchiveItem item in archive.Items)
    {
        item.DataStream.Position = 0;
        Console.WriteLine($"{item.ItemName}: {new StreamReader(item.DataStream).ReadToEnd().Length} characters");
    }
}
```

The event does not work for AES; pass the password to `Open`. If a ZipCrypto archive made by another tool reports `Password is Incorrect` with the correct password, supply the password through this event instead.

## Open a protected archive

Use `Open(fileName, password)` or `Open(stream, closeStream, password)` for ZipCrypto and AES.

- Set `CheckCrc = false` before opening AES archives. AES data has its own integrity check (`CRC check Failed` on tampered data).
- A wrong password throws a plain `Exception` (usually `Password is Incorrect` or `Incorrect Password`), not `ZipException`. With ZipCrypto it can rarely surface later, when the data is read.
- Opening without a password does **not** throw; reading `DataStream` does.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");

try
{
    using (ZipArchive archive = new ZipArchive())
    {
        archive.CheckCrc = false;   // AES only; keep the default (true) for ZipCrypto
        archive.Open("output/aes.zip", password);

        foreach (ZipArchiveItem item in archive.Items)
        {
            item.DataStream.Position = 0;
            Console.WriteLine($"{item.ItemName}: {item.DataStream.Length} bytes");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Could not open the archive: {ex.Message}");
}
```

To write the files to disk, use the safe extraction code in [read-extract.md](read-extract.md) with these `CheckCrc` and `Open` lines.

AES archives created by 7-Zip open this way. Some other AES writers produce archives that this version cannot read.

## Remove protection

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.CheckCrc = false;   // AES only
    archive.Open("output/aes.zip", password);
    archive.UnProtect();
    archive.Save("output/unprotected.zip");
}
```

## Encrypt an existing archive with AES

Calling `Protect` directly on an opened archive produces entries that fail the default CRC check when read back, so copy them into a new archive. **Empty files and folder entries are left out**; the code lists any skipped file.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
Directory.CreateDirectory("output");

using (ZipArchive source = new ZipArchive())
using (ZipArchive target = new ZipArchive())
{
    source.Open("input/archive.zip");

    foreach (ZipArchiveItem item in source.Items)
    {
        MemoryStream copy = new MemoryStream();
        item.DataStream.Position = 0;
        item.DataStream.CopyTo(copy);

        if (copy.Length == 0)
        {
            if (!item.ItemName.EndsWith("/"))
                Console.WriteLine($"Skipped empty file: {item.ItemName}");
            continue;   // AES does not support empty files
        }

        target.AddItem(new ZipArchiveItem(target, item.ItemName, copy, true, item.ExternalAttributes));
    }

    target.Protect(password, EncryptionAlgorithm.AES256);
    target.Save("output/encrypted-copy.zip");
}
```

## Add to an AES archive

Open with the password, add with `new ZipArchiveItem(...)` (never `AddFile`), and save. The password and algorithm are kept.

```csharp
using System;
using System.IO;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;   // Net.Core / NET only

string password = Environment.GetEnvironmentVariable("ZIP_PASSWORD");
Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.CheckCrc = false;
    archive.Open("output/aes.zip", password);

    archive.AddItem(new ZipArchiveItem(archive, "extra.txt",
        File.OpenRead("data/extra.txt"), true, FileAttributes.Normal));

    archive.Save("output/aes-updated.zip");
}
```
