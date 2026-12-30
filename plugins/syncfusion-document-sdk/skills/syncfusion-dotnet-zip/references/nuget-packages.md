# NuGet Packages Reference — Syncfusion Compression

Consult this file during **Step 1** of Mode 1 to choose the package for the user's application type.

## Application Type Detection Signals

| Application Type | Detection Signals |
|---|---|
| **Console / WinForms / WPF / MVC5 (.NET Framework)** | `<TargetFrameworkVersion>`, or `<TargetFramework>net4*`, or `System.Web.Mvc` 5.x |
| **Console App (.NET Core / .NET 5+)** | `<TargetFramework>net8.0` (or later) with `<Sdk>Microsoft.NET.Sdk</Sdk>` |
| **ASP.NET Core Web App / API** | `<Sdk>Microsoft.NET.Sdk.Web</Sdk>` |
| **Blazor** | `<Sdk>Microsoft.NET.Sdk.BlazorWebAssembly</Sdk>` or `Microsoft.AspNetCore.Components` |
| **WinUI / .NET MAUI** | `<UseWinUI>true</UseWinUI>` or `<UseMaui>true</UseMaui>` |

## Packages

| Application Type | NuGet Package | Install Command |
|---|---|---|
| ASP.NET Core, Blazor, Console (.NET Core / .NET 5+) | `Syncfusion.Compression.Net.Core` | `dotnet add package Syncfusion.Compression.Net.Core` |
| WinUI 3, .NET MAUI | `Syncfusion.Compression.NET` | `dotnet add package Syncfusion.Compression.NET` |
| .NET Framework (Console, WinForms, WPF, ASP.NET MVC5) | `Syncfusion.Compression.Base` | `Install-Package Syncfusion.Compression.Base` |

Add `Syncfusion.Licensing` to register a license key.

Projects that already reference a Syncfusion document library (XlsIO, DocIO, Presentation, PDF) may get a Compression package as a dependency. Check before adding one, and keep all Syncfusion packages on the same version.

## API differences between packages

| API | `Net.Core` / `NET` | `Base` (.NET Framework) |
|---|---|---|
| `ZipArchive.AddDirectory` | Not available | Available |
| `AddFile` keeps the file's last-write time | No | Yes |
| `FileAttributes` type | `Syncfusion.Compression.FileAttributes` (alias it) | `System.IO.FileAttributes` (no alias) |

All packages use `Syncfusion.Compression.Zip` (archives) and `Syncfusion.Compression` (`CompressionLevel`).
