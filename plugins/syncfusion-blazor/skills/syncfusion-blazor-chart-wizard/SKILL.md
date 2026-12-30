---
name: syncfusion-blazor-chart-wizard
description: >-
  Implement the Syncfusion Blazor Chart Wizard (SfChartWizard) for interactive,
  guided chart creation in Blazor Server, WebAssembly and Web App projects. Use
  this skill whenever the user needs to build a chart builder, bind data with
  ChartSettings (DataSource, CategoryFields, SeriesFields, SeriesType), pick a
  ChartWizardSeriesType, apply themes, size the component, enable RTL, control
  the property panel, save and load chart state as JSON (SaveChart,
  LoadChartAsync serialization), print or export to PNG, JPEG, SVG, PDF, CSV or
  XLSX (ChartExportSettings, Exporting event), or meet accessibility and
  keyboard-navigation requirements in Syncfusion.Blazor.ChartWizard.
metadata:
  author: "Syncfusion Inc"
  version: "36.1.28"
  category: "Data Visualization"
---

# Implementing Syncfusion Blazor Chart Wizard

**NuGet:** `Syncfusion.Blazor.ChartWizard` + `Syncfusion.Blazor.Themes`  
**Namespace:** `Syncfusion.Blazor.ChartWizard`

The Chart Wizard is a dialog-style component that lets users create and customize charts interactively: a property panel, 15 chart types, data binding, themes, accessibility, serialization, and export.

## When to Use This Skill

- Building interactive chart creators, dashboard builders or report generators
- Binding a data collection and letting users pick categories, series and chart type
- Exporting or printing charts (PNG, JPEG, SVG, PDF, CSV, XLSX)
- Saving and restoring chart configurations as JSON
- Theming, RTL, sizing and property-panel state
- WCAG 2.2 AA and keyboard-accessible charting

## Component Overview

- **Chart types:** 15 `ChartWizardSeriesType` values (line, column, bar, area, stacking variants, scatter, pie, spline)
- **Property panel:** real-time customization with visual controls
- **Data binding:** `IEnumerable<object>` sources through `ChartSettings`
- **Multi-series:** several series fields over category fields
- **Export:** images, PDF and data formats, plus print
- **Serialization:** `SaveChart()` and `LoadChartAsync()`
- **Theming:** 20+ built-in themes
- **Accessibility:** WCAG 2.2 AA, keyboard navigation, screen readers
- **RTL:** `EnableRtl`

## Documentation and Navigation Guide

### Getting Started

Pick the guide for your app type. Use this when creating a new project or adding the package.

- **Blazor Server**: [references/getting-started.md](references/getting-started.md)
- **Blazor WebAssembly**: [references/getting-started-wasm.md](references/getting-started-wasm.md)
- **Blazor Web App** (render modes, Auto): [references/getting-started-web-app.md](references/getting-started-web-app.md)

### Working with Data

📄 [references/working-with-data.md](references/working-with-data.md)

Use this when configuring `ChartSettings` (`DataSource`, `CategoryFields`, `SeriesFields`, `SeriesType`), single or multi-series data, `ObservableCollection` sources, or fixing a chart that shows no data.

### Appearance and Customization

📄 [references/appearance-customization.md](references/appearance-customization.md)

Use this when setting `Width`/`Height`, `Theme`, `EnableRtl`, `PropertyPanelExpanded`, or when themes do not apply.

### Accessibility

📄 [references/accessibility.md](references/accessibility.md)

Use this for WCAG 2.2 AA, WAI-ARIA, screen readers and the keyboard shortcuts (`Alt`+`J`, `Tab`, arrow keys, `Enter`, `Space`).

### Serialization

📄 [references/serialization.md](references/serialization.md)

Use this for `SaveChart()` / `LoadChartAsync()`, storing chart state (database, file, local storage) and restoring user layouts.

### Print and Export

📄 [references/print-export.md](references/print-export.md)

Use this for `ChartExportSettings` (`FileName`, `Width`, `Height`, `Orientation`), the `Exporting` event (`ChartExportingEventArgs`), supported formats and export troubleshooting.

### API Reference

📄 [references/api-reference.md](references/api-reference.md)

Use this to look up any public parameter, method, event, class or enum (`SfChartWizard`, `ChartSettings`, `ChartExportSettings`, `ChartExportingEventArgs`, `ChartWizardSeriesType`, `PageOrientation`).

## Quick Start Example

```cshtml
@using Syncfusion.Blazor.ChartWizard

<SfChartWizard Width="100%" Height="500px">
    <ChartSettings DataSource="@Data"
                   CategoryFields="@CategoryList"
                   SeriesFields="@SeriesList"
                   SeriesType="ChartWizardSeriesType.Column">
    </ChartSettings>
</SfChartWizard>

@code {
    public class OlympicsData
    {
        public string Country { get; set; }
        public int Gold { get; set; }
        public int Silver { get; set; }
        public int Bronze { get; set; }
    }

    private readonly List<string> CategoryList = new() { "Country" };
    private readonly List<string> SeriesList = new() { "Gold", "Silver", "Bronze" };

    private List<OlympicsData> Data = new()
    {
        new OlympicsData { Country = "USA",   Gold = 40, Silver = 44, Bronze = 42 },
        new OlympicsData { Country = "China", Gold = 40, Silver = 27, Bronze = 24 },
        new OlympicsData { Country = "Japan", Gold = 20, Silver = 12, Bronze = 13 }
    };
}
```

More patterns (themes, export configuration, collapsed property panel, other series types) are in the reference files above.

## Key Properties

### SfChartWizard Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| **Width** | string | "100%" | Width of the component (px or %) |
| **Height** | string | "100%" | Height of the component (px or %) |
| **Theme** | Theme | Material | Visual theme (Material, Fluent, Bootstrap, Tailwind, etc.) |
| **EnableRtl** | bool | false | Enable right-to-left layout |
| **PropertyPanelExpanded** | bool | true | Show property panel on initial render |

### ChartSettings Properties

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| **DataSource** | IEnumerable<object> | Yes | Data collection for the chart |
| **CategoryFields** | List<string> | Yes | Field names for x-axis categories |
| **SeriesFields** | List<string> | Yes | Field names for data series |
| **SeriesType** | ChartWizardSeriesType | No (default: `Line`) | Chart type (see the list below) |

### ChartExportSettings Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| **FileName** | string | "" | Name for exported file (without extension) |
| **Width** | double | NaN | Export width in pixels |
| **Height** | double | NaN | Export height in pixels |
| **Orientation** | PageOrientation | Portrait | Page orientation for PDF/print |

## ChartWizardSeriesType Values

The `SeriesType` property of `ChartSettings` takes a `ChartWizardSeriesType` value (15 in total):

- **Line:** `Line`, `StackingLine`, `StackingLine100`, `Spline`
- **Column:** `Column`, `StackingColumn`, `StackingColumn100`
- **Bar:** `Bar`, `StackingBar`, `StackingBar100`
- **Area:** `Area`, `StackingArea`, `StackingArea100`
- **Scatter:** `Scatter`
- **Circular:** `Pie`

## Setup Checklist

```bash
dotnet add package Syncfusion.Blazor.ChartWizard
```

```cshtml
@using Syncfusion.Blazor
@using Syncfusion.Blazor.ChartWizard
```

```csharp
// Program.cs
builder.Services.AddSyncfusionBlazor();
```

```html
<!-- App.razor or _Host.cshtml -->
<script src="_content/Syncfusion.Blazor.Core/scripts/syncfusion-blazor.min.js" type="text/javascript"></script>
```

Also reference a theme stylesheet from `Syncfusion.Blazor.Themes`. Requirements: .NET 8 or later, a Syncfusion license, and a Blazor Server, WebAssembly or Web App project.

## Related Components

- **Syncfusion Blazor Charts** - for programmatic chart creation without the wizard interface
- **Syncfusion Blazor DataGrid** - for tabular data
- **Syncfusion Blazor Dashboard Layout** - for arranging several charts

## Support Resources

- [Official Documentation](https://blazor.syncfusion.com/documentation/chart-wizard/getting-started)
- [API Reference](https://help.syncfusion.com/cr/blazor/Syncfusion.Blazor.ChartWizard.html)
- [Live Demos](https://blazor.syncfusion.com/demos/chart-wizard/default-functionalities)
