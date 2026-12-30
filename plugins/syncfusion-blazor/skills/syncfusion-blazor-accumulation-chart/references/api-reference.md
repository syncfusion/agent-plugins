# Accumulation Chart API Reference

Package `Syncfusion.Blazor.Charts`; `@using Syncfusion.Blazor.Charts`; `builder.Services.AddSyncfusionBlazor();`. A blank default means the type's default value or the theme's value.

## Table of Contents

- [Enums](#enums)
- [SfAccumulationChart](#sfaccumulationchart)
- [AccumulationChartSeries](#accumulationchartseries)
- [Child Components](#child-components)
- [Events](#events)
- [Templates](#templates)
- [Models](#models)
- [Public Methods](#public-methods)
- [Troubleshooting](#troubleshooting)

## Enums

| Enum | Values |
|------|--------|
| `AccumulationType` | `Pie`, `Funnel`, `Pyramid` (doughnut = `Pie` + `InnerRadius`) |
| `AccumulationSelectionMode` | `None`, `Point` |
| `SelectionPattern` | `None`, `Chessboard`, `Dots`, `DiagonalForward`, `Crosshatch`, `Pacman`, `DiagonalBackward`, `Grid`, `Turquoise`, `Star`, `Triangle`, `Circle`, `Tile`, `HorizontalDash`, `VerticalDash`, `Rectangle`, `Box`, `VerticalStripe`, `HorizontalStripe`, `Bubble` |
| `AccumulationLabelPosition` | `Inside`, `Outside` |
| `GroupMode` | `Point`, `Value` |
| `PyramidMode` | `Linear`, `Surface` |
| `ConnectorType` | `Line`, `Curve` |
| `EmptyPointMode` | `Gap`, `Zero`, `Drop`, `Average` |
| `ChartTitlePosition` | `Top`, `Right`, `Bottom`, `Left`, `Custom` |
| `Units` (annotation) | `Pixel`, `Point` |
| `Regions` (annotation) | `Chart`, `Series` |
| `LegendPosition` | `Auto`, `Top`, `Bottom`, `Left`, `Right`, `Custom` |
| `Alignment` (`Syncfusion.Blazor.Charts`, from `Syncfusion.Blazor.DataVizCommon`) | `Near`, `Center`, `Far` |
| `LabelOverflow` (`Syncfusion.Blazor`, from `Syncfusion.Blazor.Core`) | `Ellipse`, `Clip` |
| `TextWrap` (`Syncfusion.Blazor`, from `Syncfusion.Blazor.Core`) | `Normal`, `Wrap`, `AnyWhere` |
| `LegendShape` (`Syncfusion.Blazor.Charts`, from `Syncfusion.Blazor.DataVizCommon`) | `Circle`, `Rectangle`, `Triangle`, `Diamond`, `Cross`, `Multiply`, `ActualRect`, `TargetRect`, `HorizontalLine`, `VerticalLine`, `Pentagon`, `InvertedTriangle`, `SeriesType` (series default) |
| `ExportType` (`Syncfusion.Blazor.Charts`, from `Syncfusion.Blazor.DataVizCommon`) | `PNG`, `JPEG`, `SVG`, `PDF`, `XLSX`, `CSV` |
| `Syncfusion.Blazor.Theme` (from `Syncfusion.Blazor.Core`) | `Material`, `Bootstrap`, `HighContrastLight`, `Fabric`, `MaterialDark`, `FabricDark`, `HighContrast`, `BootstrapDark`, `Bootstrap4` (chart default), `Bootstrap5`, `Bootstrap5Dark`, `Tailwind`, `TailwindDark`, `Tailwind3`, `Tailwind3Dark`, `Fluent`, `FluentDark`, `Fluent2`, `Fluent2Dark`, `Fluent2HighContrast`, `Material3`, `Material3Dark` |

## SfAccumulationChart

| Parameter | Type | Default | Notes |
|-----------|------|---------|-------|
| `DataSource` | `IEnumerable<object>` | `null` | See [data-binding.md](data-binding.md) |
| `Query` | `Query` | – | Only for `SfDataManager` |
| `DataSourceChanged` | `EventCallback<object>` | – | |
| `Title`, `SubTitle` | string | empty | |
| `TitleStyle`, `SubTitleStyle` | child components (`Position`, `X`, `Y`, font members) | – | |
| `Width` | string | `"100%"` | |
| `Height` | string | – | |
| `Background`, `BackgroundImage` | string | empty | |
| `Theme` | `Theme` | `Bootstrap4` | |
| `EnableAnimation` | bool | `true` | |
| `EnableBorderOnMouseMove` | bool | `true` | |
| `EnableSmartLabels` | bool | `true` | |
| `EnableGroupingSeparator` | bool | `false` | Grouping separator in numbers |
| `EnableRtl` | bool | `false` | |
| `EnableAdaptiveRendering` | bool | `false` | Device-resolution adaptive layout |
| `SelectionMode` / `HighlightMode` | `AccumulationSelectionMode` | `None` | |
| `SelectionPattern` / `HighlightPattern` | `SelectionPattern` | `None` | |
| `HighlightColor` | string | empty | |
| `IsMultiSelect` | bool | `false` | Needs `SelectionMode=Point` |
| `SelectedDataIndexes` | `List<AccumulationChartSelectedDataIndex>` | empty | Hidden from IntelliSense |
| `Annotations` | `List<AccumulationChartAnnotation>` | empty | Hidden from IntelliSense |
| `Series` | `List<AccumulationChartSeries>` | empty | Hidden from IntelliSense |
| `ID` | string | empty | Element id |
| `CustomClass` | string | empty | CSS classes |
| `NoDataTemplate` | `RenderFragment` | `null` | |
| `ChildContent` | `RenderFragment` | – | |

Child components of the chart: `AccumulationChartSeriesCollection`, `AccumulationChartLegendSettings`, `AccumulationChartTooltipSettings`, `AccumulationChartCenterLabel`, `AccumulationChartAnnotations`, `AccumulationChartEvents`, `AccumulationChartBorder`, `AccumulationChartMargin`, `AccumulationChartCenter` (`X`, `Y` default `"50%"`), `AccumulationChartSelectedDataIndexes`.

## AccumulationChartSeries

| Parameter | Type | Default |
|-----------|------|---------|
| `DataSource` / `Query` | `IEnumerable<object>` / `Query` | `null` / new |
| `XName`, `YName`, `Name` | string | empty |
| `Type` | `AccumulationType` | `Pie` |
| `Radius` | string | `"80%"` |
| `InnerRadius` | string | `"0"` |
| `StartAngle` / `EndAngle` | double | `0` / NaN |
| `BorderRadius` | double | `0` |
| `Opacity` | double | `1` |
| `Visible` | bool | `true` |
| `EnableTooltip` | bool | `true` |
| `Explode`, `ExplodeAll` | bool | `false` |
| `ExplodeIndex` | double | NaN |
| `ExplodeOffset` | string | `"30%"` |
| `GroupTo` | string | empty |
| `GroupMode` | `GroupMode` | `Value` |
| `GapRatio` | double | `0` |
| `Width` / `Height` | string | `"80%"` (funnel/pyramid) |
| `NeckWidth` / `NeckHeight` | string | `"20%"` / `"20%"` (funnel) |
| `PyramidMode` | `PyramidMode` | `Linear` (enum first value) |
| `LegendShape` | `LegendShape` | `SeriesType` |
| `Palettes` | `string[]` | empty |
| `PointColorMapping` | string | empty |
| `TooltipMappingName` | string | empty |
| `SelectionStyle` | string | empty |
| `LegendItemTemplate` | `RenderFragment<AccumulationChartLegendInfo>` | `null` |
| `Animation` | `AccumulationChartAnimation` (`Enable` `true`, `Duration` `1000`, `Delay` `0`) | – |
| `Border` | `AccumulationChartSeriesBorder` | – |
| `DataLabel` | `AccumulationDataLabelSettings` | – |
| `EmptyPointSettings` | `AccumulationChartEmptyPointSettings` (`Fill`, `Mode`, `Border`) | – |
| `AccumulationChartLinearGradient` (`X1`,`Y1`,`X2`,`Y2`,`GradientColorStops`) / `AccumulationChartRadialGradient` (`Cx`,`Cy`,`Fx`,`Fy`,`R`,`GradientColorStops`) | child components | – |
| `AccumulationChartGradientColorStops` > `AccumulationChartGradientColorStop` (`Offset`, `Color`, `Opacity` `1`, `Brighten` `1`, `Lighten` `0`) | children | – |

## Child Components

| Component | Members (with defaults) |
|-----------|--------------------------------|
| `AccumulationDataLabelSettings` | `Visible` (`false`), `Name`, `Format`, `Position` (`Outside`), `Template` (`RenderFragment<AccumulationChartDataPointInfo>`), `Angle` `0`, `EnableRotation` `false`, `Fill`, `Rx`/`Ry` `5`, `MaxWidth` NaN, `TextOverflow` `Ellipse`, `TextWrap` `Normal`, `ShowZero` `true`, `Border`, `Font` (`AccumulationChartDataLabelFont`), `ConnectorStyle` (`AccumulationChartConnector`: `Type`, `Length`, `Color`, `Width` `1`, `DashArray`) |
| `AccumulationChartLegendSettings` | see [legend.md](legend.md) |
| `AccumulationChartTooltipSettings` | `Enable` `false`, `EnableAnimation` `true`, `EnableHighlight` `false`, `EnableMarker` `true`, `EnableTextWrap` `false`, `Duration` `300`, `FadeOutDuration` `1000`, `Fill`, `Format`, `Header`, `Opacity`, `Shared`, `Template` (`RenderFragment<object>`), `TextStyle`, `Border` |
| `AccumulationChartCenterLabel` | see [center-label.md](center-label.md) |
| `AccumulationChartAnnotation` (in `AccumulationChartAnnotations`) | `Content`, `ContentTemplate`, `CoordinateUnits` (`Pixel`), `Region` (`Chart`), `X`/`Y` (`"0"`), `Description` |
| `AccumulationChartSelectedDataIndex` | `Series` (int), `Point` (int) |

## Events

`AccumulationChartEvents` (all `Action<T>` except `OnPrintComplete`): `Loaded`, `SizeChanged`, `OnPointClick`, `OnPointRender`, `OnDataLabelRender`, `OnLegendItemRender`, `OnLegendClick`, `OnSelectionChanged`, `TooltipRender`, `Exporting`, `OnExportComplete`, `OnPrintComplete`. Args types and members: [animation-events.md](animation-events.md).

## Templates

| Template | On | Context |
|----------|----|---------|
| `Template` | `AccumulationDataLabelSettings` | `AccumulationChartDataPointInfo` |
| `Template` | `AccumulationChartTooltipSettings` | `object` |
| `LegendItemTemplate` | `AccumulationChartSeries` | `AccumulationChartLegendInfo` |
| `Template`, `HoverTemplate` | `AccumulationChartCenterLabel` | `AccumulationChartDataPointInfo` |
| `ContentTemplate` | `AccumulationChartAnnotation` | – |
| `NoDataTemplate` | `SfAccumulationChart` | – |

## Models

- `AccumulationChartDataPointInfo`: `X`, `Y` (object), `Percentage`, `Label`, `Data` (`PointInfo`).
- `AccumulationChartLegendInfo`: `Text`, `Data` (`Dictionary<string, object>`).
- `AccumulationPoints`: `X`, `Y`, `Index`, `Percentage`, `Color`, `Text`, `Label`, `Visible`, `Tooltip`.
- `AccumulationPoint`: `X`, `Y`, `SeriesIndex`, `PointIndex`.

## Public Methods

| Method | Effect |
|--------|--------|
| `Task ExportAsync(ExportType type, string fileName, PdfPageOrientation? orientation = null, bool allowDownload = true)` | Exports the chart |
| `Task PrintAsync(ElementReference elementRef = new ElementReference())` | Prints the chart |
| `void Refresh(bool shouldAnimate = true)` | Redraws (declared `async void`) |
| `Task SetAnnotationValueAsync(double annotationIndex, string content)` | Updates annotation content |

## Troubleshooting

- `Theme` is of type `Syncfusion.Blazor.Theme`.
- Center label templates need `InnerRadius` > 0 ([center-label.md](center-label.md)).
- If an enum does not resolve, add `@using Syncfusion.Blazor.Charts` (and `@using Syncfusion.Blazor` for `Theme`) or fully qualify.
- Funnel/pyramid-only members (`NeckWidth`, `NeckHeight`, `PyramidMode`, `GapRatio`) have no effect on pie series.
