#!/usr/bin/env dotnet-script
#r "nuget: Syncfusion.Compression.Net.Core"
#r "nuget: Syncfusion.Licensing"

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Syncfusion.Compression;
using Syncfusion.Compression.Zip;
using FileAttributes = Syncfusion.Compression.FileAttributes;

// Register Syncfusion License
var licenseKey = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");

if (string.IsNullOrWhiteSpace(licenseKey))
{
    var licenseFile = Path.Combine(Directory.GetCurrentDirectory(), "SyncfusionLicense.txt");

    if (File.Exists(licenseFile))
    {
        licenseKey = File.ReadAllText(licenseFile).Trim();
    }
}

if (!string.IsNullOrWhiteSpace(licenseKey))
{
    Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(licenseKey);
}

// Ensure output directory exists
Directory.CreateDirectory(Path.Combine(Directory.GetCurrentDirectory(), "output"));

try
{
    // *** INSERT OPERATION CODE HERE ***

    Console.WriteLine("SUCCESS: {output-file-path}");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"ERROR: {ex.Message}");
    Environment.Exit(1);
}
