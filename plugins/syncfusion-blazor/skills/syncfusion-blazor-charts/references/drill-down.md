# Drill Down (SfChart)

Click a point to replace the series with a deeper level of data; navigate back with a breadcrumb or code.

**Setup:** NuGet `Syncfusion.Blazor.Charts`; `@using Syncfusion.Blazor.Charts`; `builder.Services.AddSyncfusionBlazor();` (Program.cs) plus the Syncfusion theme/script references from [getting-started.md](getting-started.md).

## Members

| Member | Type | Default | Effect |
|---|---|---|---|
| `ChartDrillSettings.Enable` | `bool` | `false` (field default) | Turns drill-down on. Turning it off while drilled returns to the root level. |
| `ChartSeries.DrillDownField` | `string` | `string.Empty` | Name of the data-item property holding a `ChartSeriesDescriptor` for the next level. Empty = point does not drill. |
| `ChartSeriesDescriptor` | class | – | `Type` (`ChartSeriesType.Column`), `XName`, `YName`, `Name`, `DataSource` (`IEnumerable<object>?`), `DrillDownField`. |
| `ChartBreadcrumbSettings.Visible` | `bool` | `true` | Show breadcrumb. |
| `.HorizontalAlignment` | `BreadcrumbHorizontalAlignment` (`Left`, `Center`, `Right`) | `Left` | Breadcrumb horizontal alignment. |
| `.VerticalAlignment` | `BreadcrumbVerticalAlignment` (`Top`, `Bottom`) | `Top` | Breadcrumb vertical alignment. |
| `.RootText` | `string` | `"Home"` | Label of the root crumb. |
| `.Separator` / `.SeparatorColor` / `.SeparatorPadding` | `string` / `string?` / `double` | `"/"` / `null` / `5` | Separator between crumbs. |
| `.Format` | `string` | `string.Empty` | Crumb text format; `${value}` is replaced by the label. |
| `.CollapseMode` | `BreadcrumbCollapseMode` (`Auto`, `Wrap`, `None`) | `Auto` | Behavior when crumbs do not fit. |
| `.Focusable` / `.AccessibilityRole` / `.AccessibilityDescription` | `bool` / `string` / `string` | `true` / `"button"` / empty | Accessibility. |
| `ChartBreadcrumbTextStyle` (child) | `Size`, `FontFamily`, `FontWeight`, `FontStyle`, `Color` | – | Crumb text style. |

Events (inside `<ChartEvents>`): `OnDrillDownStarting`, `OnDrillUpStarting` (`EventCallback<ChartDrillStartingEventArgs>`, set `Cancel = true` to stop) and `OnDrillDownCompleted`, `OnDrillUpCompleted` (`EventCallback<ChartDrillEventArgs>`).
`ChartDrillEventArgs`: `EventName`, `FromLevel`, `ToLevel`, `SeriesIndex?`, `PointIndex?`, `PointX`, `PointY`, `Path`, `Label`, `Descriptor`.

Methods on `SfChart`: `Task DrillUpAsync(int? level = null)` (one level up, or to `level`; `0` = root) and `Task ResetDrillDownLevelAsync()`.

## Example

```razor
@using Syncfusion.Blazor.Charts

<SfChart @ref="chart">
    <ChartDrillSettings Enable="true" />
    <ChartBreadcrumbSettings RootText="All regions" />
    <ChartEvents OnDrillDownCompleted="@(args => path = args.Path)" />
    <ChartPrimaryXAxis ValueType="Syncfusion.Blazor.Charts.ValueType.Category" />
    <ChartSeriesCollection>
        <ChartSeries DataSource="@Regions" XName="Region" YName="Sales"
                     Type="ChartSeriesType.Column" DrillDownField="Stores" />
    </ChartSeriesCollection>
</SfChart>
<button @onclick="() => chart!.DrillUpAsync()">Up</button>
<button @onclick="() => chart!.ResetDrillDownLevelAsync()">Reset</button>

@code {
    SfChart? chart;
    string path = "";
    public class RegionSales
    {
        public string Region { get; set; } = "";
        public double Sales { get; set; }
        public ChartSeriesDescriptor? Stores { get; set; }
    }
    List<RegionSales> Regions = new()
    {
        new() { Region = "North", Sales = 50, Stores = new ChartSeriesDescriptor {
            XName = "Name", YName = "Sales", Name = "North stores",
            DataSource = new List<StoreSales> { new() { Name = "A", Sales = 20 }, new() { Name = "B", Sales = 30 } } } },
        new() { Region = "South", Sales = 40 }
    };
    public class StoreSales { public string Name { get; set; } = ""; public double Sales { get; set; } }
}
```

## Troubleshooting

- Nothing happens on click: `ChartDrillSettings.Enable` must be `true`; the data-item property named by `DrillDownField` must exist, be public, and return a `ChartSeriesDescriptor` with non-null `DataSource`. Otherwise the point is a leaf and no event is raised.
- Trimmed/AOT (WebAssembly) apps: the property is read by reflection — keep public properties of the data item type (for example `[DynamicDependency]`) or points become leaves (a warning is logged).
- `SelectionMode` is ignored while drill-down is enabled (a warning is logged).
- Axis-label and legend clicks never drill. Rapid duplicate clicks during a running drill are dropped.
- `DrillUpAsync` / `ResetDrillDownLevelAsync` do nothing when drill-down is disabled (and reset does nothing at the root).
- To drill at every level, set `DrillDownField` on each descriptor too.
