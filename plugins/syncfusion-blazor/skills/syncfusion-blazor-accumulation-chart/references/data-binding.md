# Data Binding, Data Adaptors and No-Data Template

## Table of Contents

- [Members](#members)
- [Local Data](#local-data)
- [Remote Data and Data Adaptors](#remote-data-and-data-adaptors)
- [No Data Template](#no-data-template)
- [Troubleshooting](#troubleshooting)

**Requires:** NuGet `Syncfusion.Blazor.Charts` (depends on `Syncfusion.Blazor.Data`, `Syncfusion.Blazor.Core`); `@using Syncfusion.Blazor.Charts`, `@using Syncfusion.Blazor.Data`; `builder.Services.AddSyncfusionBlazor();` (see [getting-started.md](getting-started.md)).

## Members

| Member | On | Type | Default | Effect |
|--------|----|------|---------|--------|
| `DataSource` | `SfAccumulationChart` / `AccumulationChartSeries` | `IEnumerable<object>` | `null` | Data; series value wins, otherwise the chart value is used |
| `Query` | chart / series | `Query` | new `Query` (series) | Filters data; applies only when the source is an `SfDataManager` |
| `DataSourceChanged` | chart | `EventCallback<object>` | – | Raised when the chart data source changes |
| `XName` / `YName` | series | string | empty | Category / value fields |
| `PointColorMapping` | series | string | empty | Field holding per-point color |
| `TooltipMappingName` | series | string | empty | Field used for tooltip text |
| `NoDataTemplate` | chart | `RenderFragment` | `null` | Content shown when there is no data |

## Local Data

```razor
<SfAccumulationChart>
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries DataSource="@Items" XName="Browser" YName="Users" />
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>

@code {
    public record Stat(string Browser, double Users);
    List<Stat> Items = new() { new("Chrome", 37), new("Safari", 19) };
}
```

## Remote Data and Data Adaptors

Use `SfDataManager` (from `Syncfusion.Blazor.Data`) as the data source for remote services or a custom adaptor, with `Query` to filter. Adaptor names (`Adaptors` enum values, `DataAdaptor` subclasses) are defined in `Syncfusion.Blazor.Data`.

```razor
@using Syncfusion.Blazor.Data

<SfAccumulationChart>
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries XName="Browser" YName="Users" Query="@UsersQuery">
            <SfDataManager Url="https://example.org/api/stats" Adaptor="Adaptors.WebApiAdaptor" />
        </AccumulationChartSeries>
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>

@code {
    Query UsersQuery = new Query().Take(10);
}
```

## No Data Template

```razor
<SfAccumulationChart>
    <NoDataTemplate><div>No data available to display.</div></NoDataTemplate>
    <ChildContent>
        <AccumulationChartSeriesCollection>
            <AccumulationChartSeries DataSource="@Items" XName="Browser" YName="Users" />
        </AccumulationChartSeriesCollection>
    </ChildContent>
</SfAccumulationChart>
```

## Troubleshooting

- `Query` has no effect: it applies only when `DataSource` is an `SfDataManager`.
- Child content placed next to `NoDataTemplate` must be wrapped in `<ChildContent>`.
- Remote data not shown: check `SfDataManager` URL/adaptor and that `XName`/`YName` match returned fields.
