# API Reference: Syncfusion Blazor 3D Charts

Namespace `Syncfusion.Blazor.Chart3D` (NuGet `Syncfusion.Blazor.Chart3D`). Two components ship in the package:

- `SfChart3D` - column/bar/stacked 3D charts (this file).
- `SfCircularChart3D` - 3D pie/doughnut (see [circular-chart-3d.md](circular-chart-3d.md)).

A blank default means the type's default value.

## Table of Contents
- [SfChart3D parameters](#sfchart3d-parameters)
- [SfChart3D methods](#sfchart3d-methods)
- [SfChart3D events](#sfchart3d-events)
- [Child components](#child-components)
- [Chart3DSeries](#chart3dseries)
- [Axis (Chart3DPrimaryXAxis, Chart3DPrimaryYAxis, Chart3DAxis)](#axis)
- [Legend](#legend)
- [Tooltip](#tooltip)
- [Data label, empty points, animation, border](#data-label-empty-points-animation-border)
- [Title, margin, border, fonts](#title-margin-border-fonts)
- [Selection models](#selection-models)
- [Enumerations](#enumerations)
- [Not supported in 3D](#not-supported-in-3d)

## SfChart3D parameters

| Parameter | Type | Default | Notes |
|---|---|---|---|
| `ID` | `string` | generated | Element id |
| `Width`, `Height` | `string` | `"100%"` | CSS size |
| `Title`, `SubTitle` | `string` | empty | |
| `Theme` | `Theme` | `Bootstrap5` | |
| `Palettes` | `string[]` | empty | Series/point color palette |
| `BackgroundColor` | `string` | | Chart background |
| `BackgroundImage` | `string` | empty | |
| `WallColor` | `string` | empty | |
| `WallSize` | `double` | `2` | |
| `Depth` | `double` | `50` | |
| `PerspectiveAngle` | `double` | `90` | |
| `EnableRotation` | `bool` | `false` | Drag to rotate |
| `RotationAngle`, `TiltAngle` | `double` | `0` | |
| `EnableSideBySidePlacement` | `bool` | `true` | |
| `IsTransposed` | `bool` | `false` | |
| `UseGroupingSeparator` | `bool` | `false` | |
| `DataSource` | `IEnumerable<object>` | null | Chart-level data (series may override) |
| `Query` | `Query` | | Used with `SfDataManager` |
| `SelectionMode` | `SelectionMode` | `None` | |
| `AllowMultiSelection` | `bool` | `false` | |
| `SelectionPattern` | `SelectionPattern` | `None` | |
| `HighlightMode` | `HighlightMode` | `None` | |
| `HighlightColor` | `string` | | |
| `HighlightPattern` | `SelectionPattern` | `None` | |
| `AccessibilityDescription` | `string` | empty | |
| `TabIndex` | `double` | `0` | |
| `CssClass` | `string` | empty | |
| `ChildContent` | `RenderFragment` | | Axes, series, legend, tooltip ... |

## SfChart3D methods

| Method | Description |
|---|---|
| `Task RefreshAsync(bool shouldAnimate = true)` | Re-renders the chart (use after mutating data in place) |
| `Task PrintAsync(ElementReference elementRef = default)` | Prints the chart (or the given element) |
| `Task ExportAsync(ExportType type, string fileName, PdfPageOrientation? orientation = null, bool allowDownload = true, bool isBase64 = false)` | Exports the chart as PNG, JPEG, SVG or PDF. `XLSX` and `CSV` are not supported on `SfChart3D` |

## SfChart3D events

Declared directly on `SfChart3D` as `Action<TArgs>` parameters. Full table and args members: [events.md](events.md).

`Created`, `SizeChanged`, `AxisRangeRendered`, `AxisLabelRendering`, `SeriesRendering`, `PointRendering`, `DataLabelRendering`, `LegendItemRendering`, `TooltipRendering`, `PointClick`, `LegendClick`, `SelectionChanged`, `MouseClick`, `MouseDown`, `MouseUp`, `MouseMove`, `ExportCompleted`, `PrintCompleted`.

## Child components

| Component | Purpose | Parent |
|---|---|---|
| `Chart3DPrimaryXAxis`, `Chart3DPrimaryYAxis` | Primary axes | `SfChart3D` |
| `Chart3DAxes` > `Chart3DAxis` | Additional axes | `SfChart3D` |
| `Chart3DRows` > `Chart3DRow`, `Chart3DColumns` > `Chart3DColumn` | Panes ([multiple-panes.md](multiple-panes.md)) | `SfChart3D` |
| `Chart3DSeriesCollection` > `Chart3DSeries` | Series | `SfChart3D` |
| `Chart3DLegendSettings` | Legend | `SfChart3D` |
| `Chart3DTooltipSettings` | Tooltip | `SfChart3D` |
| `Chart3DSelectedDataIndexes` > `Chart3DSelectedDataIndex` | Pre-selected points | `SfChart3D` |
| `Chart3DTitleStyle`, `Chart3DSubTitleStyle` (+ `Chart3DTitleBorder`, `Chart3DSubTitleBorder`) | Title styling | `SfChart3D` |
| `Chart3DBorder`, `Chart3DMargin` | Chart border / margin | `SfChart3D` |
| `Chart3DDataLabel` (+ `Chart3DDataLabelBorder`, `Chart3DDataLabelFont`, `Chart3DDataLabelMargin`) | Data labels | `Chart3DSeries` |
| `Chart3DEmptyPointSettings`, `Chart3DAnimation`, `Chart3DSeriesBorder` | Series options | `Chart3DSeries` |

## Chart3DSeries

| Parameter | Type | Default |
|---|---|---|
| `DataSource` | `IEnumerable<object>` | null |
| `Query` | `Query` | (only with `SfDataManager`) |
| `XName`, `YName` | `string` | empty |
| `Name` | `string` | empty |
| `Type` | `Chart3DSeriesType` | `Column` |
| `Fill`, `PointColor` | `string` | |
| `Opacity` | `double` | `1` |
| `Visible` | `bool` | `true` |
| `XAxisName`, `YAxisName` | `string` | primary axes |
| `StackingGroup`, `GroupName` | `string` | empty |
| `ColumnWidth` | `double` | `NaN` (auto) |
| `ColumnSpacing` | `double` | `0.1` |
| `ColumnFacet` | `Chart3DShapeType` | `Rectangle` |
| `EnableTooltip` | `bool` | `true` |
| `TooltipFormat`, `TooltipField` | `string` | |
| `LegendShape` | `LegendShape` | `SeriesType` |

## Axis

Applies to `Chart3DPrimaryXAxis`, `Chart3DPrimaryYAxis`, `Chart3DAxis`.

| Parameter | Type | Default |
|---|---|---|
| `Name` | `string` | empty |
| `Title` | `string` | empty |
| `ValueType` | `ValueType` | `Double` |
| `Minimum`, `Maximum` | `object` | auto |
| `Interval` | `double` | `NaN` (auto) |
| `DesiredIntervals`, `MaximumLabels` | `double` | `NaN`, |
| `IntervalType` | `IntervalType` | `Auto` |
| `RangePadding` | `ChartRangePadding` | `Auto` |
| `LabelFormat`, `Format` | `string` | empty |
| `LabelPlacement` | `LabelPlacement` | `OnTicks` |
| `EdgeLabelPlacement` | `EdgeLabelPlacement` | `None` |
| `LabelIntersectAction` | `LabelIntersectAction` | `Trim` |
| `LabelRotationAngle`, `TitleRotationAngle` | `double` | |
| `LabelPadding`, `TitlePadding` | `double` | |
| `MaximumLabelWidth` | `double` | `34` |
| `EnableTrim` | `bool` | |
| `Visible` | `bool` | `true` |
| `OpposedPosition`, `IsInversed`, `IsIndexed` | `bool` | |
| `StartFromZero` | `bool` | `true` |
| `LogBase` | `double` | `10` |
| `MinorTicksPerInterval` | `double` | |
| `PlotOffset`, `PlotOffsetLeft/Right/Top/Bottom` | `double` | |
| `RowIndex`, `ColumnIndex`, `Span` | `double`, `double`, `int` | |

Axis children: `Chart3DAxisLabelStyle`, `Chart3DAxisTitleStyle` (font members: `Color`, `FontFamily`, `FontSize`, `FontStyle`, `FontWeight`, `Opacity`, `TextAlignment`, `TextOverflow`), `Chart3DMajorGridLines`, `Chart3DMinorGridLines` (`Color`, `Width`), `Chart3DMajorTickLines`, `Chart3DMinorTickLines` (`Color`, `Width`, `Height`). `Chart3DRow` has `Height` (string), `Chart3DColumn` has `Width` (string).

## Legend

`Chart3DLegendSettings`:

| Parameter | Type | Default |
|---|---|---|
| `Visible` | `bool` | `true` |
| `Position` | `LegendPosition` | `Auto` |
| `Alignment` | `Alignment` | `Center` |
| `Mode` | `Chart3DLegendMode` | `Series` |
| `ToggleVisibility` | `bool` | `true` |
| `EnableHighlight` | `bool` | |
| `Width`, `Height` | `string` | |
| `Padding`, `ShapePadding` | `double` | `8`, `8` |
| `ItemPadding` | `double` | |
| `ShapeWidth`, `ShapeHeight` | `double` | `10` |
| `Background` | `string` | transparent |
| `Opacity` | `double` | `1` |
| `Title` | `string` | empty |
| `TitlePosition` | `Chart3DLegendTitlePosition` | `Top` |
| `MaximumTitleWidth` | `double` | `100` |
| `MaximumLabelWidth` | `double` | |
| `TextWrap` | `TextWrap` (shared enum) | |
| `TextOverflow` | `LabelOverflow` (shared enum) | |
| `AllowPaging` | `bool` | `true` |
| `IsInversed`, `Reverse` | `bool` | `false` |
| `AccessibilityDescription` | `string` | |

Children: `Chart3DLocation` (`X`, `Y`, for `Position="Custom"`), `Chart3DLegendBorder`, `Chart3DLegendMargin`, `Chart3DLegendContainerPadding` (`Left`, `Right`, `Top`, `Bottom`), `Chart3DLegendTextStyle`, `Chart3DLegendTitleStyle`.

## Tooltip

`Chart3DTooltipSettings`: `Enable` (bool), `EnableMarker` (`true`), `Fill`, `Header`, `Opacity`, `Format`, `EnableAnimation` (`true`), `Duration` (`300`), `FadeOutDuration` (`1000`), `FadeOutMode` (`Chart3DFadeOutMode`: `Move`/`Click`), `EnableTextWrap`, `Chart3DTooltipTemplate` (`RenderFragment<object>`). Children: `Chart3DTooltipBorder`, `Chart3DTooltipTextStyle`, `Chart3DTooltipLocation`.

## Data label, empty points, animation, border

| Component | Members |
|---|---|
| `Chart3DDataLabel` | `Visible`, `NameField`, `Fill` (transparent), `Format`, `Opacity` (`1`), `DataLabelAngle`, `EnableRotation`, `Position` (`Chart3DDataLabelPosition`, default `Middle`), `Chart3DDataLabelTemplate` (`RenderFragment<Chart3DDataPointInfo>`) |
| `Chart3DEmptyPointSettings` | `Mode` (`EmptyPointMode`, default `Gap`), `Fill` |
| `Chart3DAnimation` | `Enable` (`true`), `Duration` (`2000`), `Delay` (`0`) |
| `Chart3DSeriesBorder`, `Chart3DDataLabelBorder` | `Color`, `Width` |

## Title, margin, border, fonts

| Component | Members |
|---|---|
| `Chart3DTitleStyle`, `Chart3DSubTitleStyle` | font members + `Position` (`Chart3DTitlePosition`, `Top`), `X`, `Y`, `Background` (`Transparent`) |
| `Chart3DTitleBorder`, `Chart3DSubTitleBorder` | `Color`, `Width`, `CornerRadius` |
| `Chart3DBorder` | `Color`, `Width` |
| `Chart3DMargin` | `Left`, `Right`, `Top`, `Bottom` |

## Selection models

`Chart3DSelectedDataIndex`: `Series` (int), `Point` (int). Container: `Chart3DSelectedDataIndexes`.

## Enumerations

| Enum | Values |
|---|---|
| `Chart3DSeriesType` | `Column`, `Bar`, `StackingColumn`, `StackingBar`, `StackingColumn100`, `StackingBar100` |
| `Chart3DShapeType` | `Rectangle`, `Cylinder` |
| `Chart3DDataLabelPosition` | `Top`, `Bottom`, `Middle` |
| `Chart3DLegendMode` | `Series`, `Point` |
| `Chart3DLegendTitlePosition` | `Top`, `Bottom`, `Right`, `Left` |
| `Chart3DFadeOutMode` | `Move`, `Click` |
| `Chart3DTitlePosition` | `Top`, `Right`, `Bottom`, `Left`, `Custom` |
| `LegendPosition` | `Auto`, `Bottom`, `Top`, `Left`, `Right`, `Custom` |
| `LegendShape` | `Circle`, `Rectangle`, `Triangle`, `Diamond`, `Cross`, `Multiply`, `ActualRect`, `TargetRect`, `HorizontalLine`, `VerticalLine`, `Pentagon`, `InvertedTriangle`, `SeriesType` |
| `Alignment` | `Near`, `Center`, `Far` |
| `TextOverflow` | `None`, `Trim`, `Wrap` |
| `ExportType` | `PNG`, `JPEG`, `SVG`, `PDF`, `XLSX`, `CSV` (`SfChart3D.ExportAsync` supports `PNG`, `JPEG`, `SVG`, `PDF` only; `SfCircularChart3D.ExportAsync` supports all six) |
| `SelectionMode` | `None`, `Series`, `Point`, `Cluster` |
| `HighlightMode` | `None`, `Series`, `Point`, `Cluster` |
| `SelectionPattern` | `None`, `Chessboard`, `Dots`, `DiagonalForward`, `Crosshatch`, `Pacman`, `DiagonalBackward`, `Grid`, `Turquoise`, `Star`, `Triangle`, `Circle`, `Tile`, `HorizontalDash`, `VerticalDash`, `Rectangle`, `Box`, `VerticalStripe`, `HorizontalStripe`, `Bubble` |
| `ValueType` | `Double`, `DateTime`, `Category`, `Logarithmic`, `DateTimeCategory` |
| `IntervalType` | `Auto`, `Years`, `Months`, `Days`, `Hours`, `Minutes`, `Seconds` |
| `LabelPlacement` | `BetweenTicks`, `OnTicks` |
| `LabelIntersectAction` | `None`, `Hide`, `Trim`, `Wrap`, `MultipleRows`, `Rotate45`, `Rotate90` |
| `EdgeLabelPlacement` | `None`, `Hide`, `Shift` |
| `ChartRangePadding` | `Auto`, `None`, `Normal`, `Additional`, `Round` |
| `EmptyPointMode` | `Gap`, `Zero`, `Drop`, `Average` |

## Not supported in 3D

This is the single full list; other files link here.

`SfChart3D` and `SfCircularChart3D` do not support: Drill Down, Linked Series Visibility, zooming/panning, crosshair, trackball, trendlines, technical indicators, annotations, striplines, axis crossing, scrollbars, multi-level labels or shared tooltip. Do not generate code using these on either component; use the 2D `SfChart` / `SfAccumulationChart` skills instead.

Series types: `SfChart3D` supports only column, bar and stacked series; `SfCircularChart3D` supports only pie and doughnut (via `InnerRadius`) series.
