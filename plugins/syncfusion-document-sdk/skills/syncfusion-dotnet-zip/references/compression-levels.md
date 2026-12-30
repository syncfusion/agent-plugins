# Compression Levels

`CompressionLevel` (namespace `Syncfusion.Compression`): `NoCompression`, `BestSpeed`, `BelowNormal`, `Normal`, `AboveNormal`, `Best`.

`ZipArchive.DefaultCompressionLevel` and `ZipArchiveItem.CompressionLevel` **do not change the output** with the default compressor. Use one of the two techniques below.

`System.IO.Compression` also has `CompressionLevel` (and `ZipArchive`) types. If both namespaces are imported, the unqualified name fails with `CS0104`; qualify it, or add `using CompressionLevel = Syncfusion.Compression.CompressionLevel;`.

## Choose a level with `NetCompressor`

Set `CreateCompressor` before `Save`. It applies to the entries compressed by that archive. Higher levels are not guaranteed to be smaller for every input; measure with your data.

```csharp
using System.IO;
using Syncfusion.Compression;
using Syncfusion.Compression.Zip;

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    archive.CreateCompressor = output => new NetCompressor(CompressionLevel.BestSpeed, output);
    archive.AddFile("data/report.txt");
    archive.Save("output/fast.zip");
}
```

## Store without compression

Use for data that is already compressed (JPEG, MP4, other zips).

```csharp
using System.IO;
using Syncfusion.Compression.Zip;

Directory.CreateDirectory("output");

using (ZipArchive archive = new ZipArchive())
{
    ZipArchiveItem item = archive.AddFile("data/photo.jpg");
    item.CompressionMethod = CompressionMethod.Stored;
    archive.Save("output/stored.zip");
}
```

`UseNetCompression = true` switches the archive to the library's own compressor at the `Best` level.

Only `Stored` and `Deflated` entries can be read. Other methods (BZIP2, LZMA, and so on) throw when the data is accessed.
