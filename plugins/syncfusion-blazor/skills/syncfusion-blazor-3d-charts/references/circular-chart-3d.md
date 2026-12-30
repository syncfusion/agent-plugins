# SfCircularChart3D (3D Pie and Doughnut)

`SfCircularChart3D` (namespace `Syncfusion.Blazor.Chart3D`, same NuGet package `Syncfusion.Blazor.Chart3D`) renders pie and doughnut series as 3D polygon meshes projected to SVG. It is a separate component from `SfChart3D`: parameters, child tags and event arg types are prefixed `CircularChart3D`, and it has no axes.

## Table of Contents
- [Minimal pie](#minimal-pie)
- [Doughnut, explode, angles](#doughnut-explode-angles)
- [Component parameters](#component-parameters)
- [Series parameters](#series-parameters)
- [Child components](#child-components)
- [Data labels](#data-labels)
- [Legend](#legend)
- [Tooltip](#tooltip)
- [Selection and highlight](#selection-and-highlight)
- [Events](#events)
- [Methods](#methods)
- [Enumerations](#enumerations)
- [Troubleshooting](#troubleshooting)

## Minimal pie

```razor
@using Syncfusion.Blazor.Chart3D

<SfCircularChart3D Title="Revenue by Region" Depth="60" Tilt="-30" RotationAngle="20" EnableRotation="true">
    <CircularChart3DSeriesCollection>
        <CircularChart3DSeries DataSource="@SalesData" XName="Region" YName="Revenue">
            <CircularChart3DDataLabelSettings Visible="true" Position="CircularChart3DLabelPosition.Outside" />
        </CircularChart3DSeries>
    </CircularChart3DSeriesCollection>
    <CircularChart3DLegendSettings Visible="true" Position="Syncfusion.Blazor.Chart3D.LegendPosition.Right" />
    <CircularChart3DTooltipSettings Enable="true" />
</SfCircularChart3D>

@code {
    public record RegionSales(string Region, double Revenue);
    List<RegionSales> SalesData = new() { new("North America", 42), new("Europe", 28), new("Asia Pacific", 20), new("Other", 10) };
}
```

Setup is identical to `SfChart3D` ([getting-started.md](getting-started.md)): package, `AddSyncfusionBlazor()`, themes and scripts.

## Doughnut, explode, angles

```razor
<SfCircularChart3D Title="Doughnut" Depth="40" Tilt="-35">
    <CircularChart3DSeriesCollection>
        <CircularChart3DSeries DataSource="@SalesData" XName="Region" YName="Revenue"
                               InnerRadius="55%" Radius="80%" StartAngle="0" EndAngle="360"
                               Explode="true" ExplodeIndex="0" ExplodeOffset="20%" />
    </CircularChart3DSeriesCollection>
</SfCircularChart3D>
```

`InnerRadius="0%"` (default) is a pie; any larger value is a doughnut.

## Component parameters

| Parameter | Type | Default |
|---|---|---|
| `Width`, `Height` | `string` | |
| `Background`, `BackgroundImage` | `string` | |
| `Theme` | `Theme` | |
| `Title`, `SubTitle` | `string` | |
| `Depth` | `double` | `50` |
| `Tilt` | `double` | `0` (negative shows the top face) |
| `RotationAngle` | `double` | `0` (static view angle, independent of `EnableRotation`) |
| `EnableRotation` | `bool` | `false` (drag to rotate) |
| `EnableAnimation` | `bool` | |
| `EnableSmartLabels` | `bool` | |
| `EnableSelection` | `bool` | `false` |
| `SelectionPattern`, `HighlightPattern` | `SelectionPattern` | `None` |
| `AllowMultiSelection` | `bool` | `false` |
| `EnableHighlight` | `bool` | `false` |
| `HighlightColor` | `string` | empty |
| `EnableGroupingSeparator` | `bool` | `false` |
| `Palettes` | `string[]` | |
| `DataSource`, `Query`, `DataManager` | chart-level data | |
| `TabIndex` | `int` | `0` |
| `CustomClass`, `AccessibilityDescription` | `string` | empty |

## Series parameters

`CircularChart3DSeries`: `DataSource`, `Query`, `DataManager`, `XName`, `YName`, `Name`, `Radius`, `InnerRadius` (`"0%"`), `StartAngle`, `EndAngle` (`360`), `Visible` (`true`), `Opacity` (`1`), `TooltipMappingName`, `PointColorMapping`, `Palettes`, `LegendShape` (`SeriesType`), `LegendImageUrl`, `Explode`, `ExplodeAll`, `ExplodeIndex` (`int?`), `ExplodeOffset` (`"30%"`).

## Child components

| Tag | Key members |
|---|---|
| `CircularChart3DSeriesCollection` > `CircularChart3DSeries` | above |
| `CircularChart3DDataLabelSettings` | `Visible`, `Position`, `Name`, `Format`, `Fill`, `Angle`, `EnableRotation`, `MaxWidth`, `Template`; children `CircularChart3DDataLabelBorder`, `CircularChart3DDataLabelFont`, `CircularChart3DConnector` (`Color`, `Width`, `Length`, `DashArray`) |
| `CircularChart3DEmptyPointSettings` | `Mode` (`EmptyPointMode`), `Fill` |
| `CircularChart3DAnimation` | `Enable`, `Duration`, `Delay` |
| `CircularChart3DLegendSettings` | see Legend |
| `CircularChart3DTooltipSettings` | see Tooltip |
| `CircularChart3DSelectedDataIndexes` > `CircularChart3DSelectedDataIndex` | `Series`, `Point` |
| `CircularChart3DTitleStyle`, `CircularChart3DSubTitleStyle` | font members `Size`, `Color`, `FontFamily`, `FontWeight`, `FontStyle`, `Opacity`, `TextAlignment`, `TextOverflow` |
| `CircularChart3DBorder` | `Color`, `Width` |
| `CircularChart3DMargin` | `Left`, `Right`, `Top`, `Bottom` |

## Data labels

```razor
<CircularChart3DSeries DataSource="@SalesData" XName="Region" YName="Revenue">
    <CircularChart3DDataLabelSettings Visible="true" Position="CircularChart3DLabelPosition.Inside" Format="${point.x}: ${point.y}">
        <CircularChart3DConnector Color="#888" Width="1" />
    </CircularChart3DDataLabelSettings>
</CircularChart3DSeries>
```

Set `EnableSmartLabels="true"` on the chart to reduce label overlap. `Template` is a `RenderFragment<CircularChart3DPointInfo>`. `Format` accepts the tokens `${point.x}`, `${point.y}`, `${point.percentage}` and `${point.text}`, or a .NET numeric format such as `"N1"` or `"C0"` that formats the Y value. When `Name` maps a data field, that field's text is shown unless `Format` contains `${point.text}`.

> `SfChart3D` tilts with `TiltAngle`; `SfCircularChart3D` uses `Tilt`. Do not mix the two names.

## Legend

`CircularChart3DLegendSettings`: `Visible`, `Position` (`LegendPosition`), `Alignment`, `ToggleVisibility`, `EnableHighlight`, `ShapeWidth`, `ShapeHeight`, `ShapePadding`, `Padding`, `ItemPadding`, `Width`, `Height`, `Background`, `Opacity`, `AccessibilityDescription`, `TabIndex`, `Title`, `TitlePosition` (`Chart3DLegendTitlePosition`), `MaximumTitleWidth`, `TextWrap`, `TextOverflow`, `MaxWidth`, `AllowPaging`, `IsInversed`, `Reverse`. Children: `CircularChart3DLocation` (for `Position="Custom"`), `CircularChart3DLegendBorder`, `CircularChart3DLegendMargin`, `CircularChart3DLegendTextStyle`, `CircularChart3DLegendTitleStyle`. Legend items are points; clicking one toggles that slice when `ToggleVisibility` is true.

## Tooltip

`CircularChart3DTooltipSettings`: `Enable`, `Format`, `Header`, `Fill`, `Opacity`, `EnableAnimation`, `Duration`, `FadeOutDuration`, `EnableTextWrap`, `EnableMarker`, `Template` (`RenderFragment<CircularChart3DPointInfo>`); children `CircularChart3DTooltipBorder`, `CircularChart3DTooltipTextStyle`.

## Selection and highlight

```razor
<SfCircularChart3D EnableSelection="true" AllowMultiSelection="true" SelectionPattern="SelectionPattern.Dots"
                   EnableHighlight="true" HighlightPattern="SelectionPattern.Chessboard" HighlightColor="#FFC107"
                   SelectionChanged="@OnSelection">
    <CircularChart3DSeriesCollection>
        <CircularChart3DSeries DataSource="@SalesData" XName="Region" YName="Revenue" />
    </CircularChart3DSeriesCollection>
    <CircularChart3DSelectedDataIndexes>
        <CircularChart3DSelectedDataIndex Series="0" Point="0" />
    </CircularChart3DSelectedDataIndexes>
</SfCircularChart3D>
@code { void OnSelection(CircularChart3DSelectionChangedEventArgs args) { } }
```

Unlike `SfChart3D` there is no `SelectionMode`; selection is on/off via `EnableSelection`.

## Events

All are `Action<T>` parameters on `SfCircularChart3D` (`PrintCompleted` is `Action`):

| Parameter | Args |
|---|---|
| `Loaded` | `CircularChart3DLoadedEventArgs` (`Name`, `Theme`, `Chart`) |
| `SeriesRendering` | `CircularChart3DSeriesRenderEventArgs` (`Series`, `Data`) |
| `PointRendering` | `CircularChart3DPointRenderEventArgs` (`Series`, `SeriesIndex`, `Point`, `Fill`, `BorderColor`, `BorderWidth`) |
| `DataLabelRendering` | `CircularChart3DDataLabelRenderEventArgs` (`Text`, `Color`, `BorderColor`, `BorderWidth`, `FontSize`, `FontFamily`, `FontWeight`, `FontStyle`, `Point`, `Series`) |
| `TooltipRendering` | `CircularChart3DTooltipRenderEventArgs` (`HeaderText`, `Text`, `Point`, `Series`, `Data`, `TextStyle`, `Template`) |
| `LegendItemRendering` | `CircularChart3DLegendRenderEventArgs` (`Text`, `Fill`, `Shape`, `PointIndex`, `Series`) |
| `LegendClick` | `CircularChart3DLegendClickEventArgs` (`Text`, `PointIndex`, `IsPointVisible`, `LegendShape`, `Point`, `Series`, `Chart`) |
| `PointClick` | `CircularChart3DPointClickEventArgs` (`X`, `Y`, `PageX`, `PageY`, `SeriesIndex`, `PointIndex`, `Point`, `Series`, `Chart`) |
| `SelectionChanged` | `CircularChart3DSelectionChangedEventArgs` (`SelectedDataIndexes`, `SelectedDataValues`) |
| `SizeChanged` | `CircularChart3DResizedEventArgs` (`PreviousSize`, `CurrentSize`, `Chart`) |
| `ExportCompleted` | `CircularChart3DExportedEventArgs` (`Type`, `FileName`, `DataUrl`, `Base64`) |
| `MouseClick`/`MouseDown`/`MouseUp`/`MouseMove` | `CircularChart3DMouseEventArgs` (`Target`, `X`, `Y`) |

Rendering args derive from `CircularChart3DCancelEventArgs` (`Name`, `Cancel`). `CircularChart3DPointInfo` exposes `X`, `Y`, `Index`, `SeriesIndex`, `Percentage`, `StartAngle`, `EndAngle`, `MidAngle`, `Color`, `Label`, `Visible`, `IsEmpty`, `IsExploded`, `Data`.

## Methods

| Method | Notes |
|---|---|
| `Task RefreshAsync(bool shouldAnimate = true)` | Re-render after data changes |
| `Task PrintAsync(ElementReference elementRef = default)` | |
| `Task ExportAsync(ExportType type, string fileName = "CircularChart3D", PdfPageOrientation? orientation = null, bool allowDownload = true, bool isBase64 = false)` | |

## Enumerations

`CircularChart3DLabelPosition`: `Inside`, `Outside`. Shared: `LegendPosition`, `Alignment`, `SelectionPattern`, `EmptyPointMode`, `ExportType`, `LegendShape`, `Chart3DLegendTitlePosition`.

## Troubleshooting

| Symptom | Fix |
|---|---|
| Looks flat | Increase `Depth`, set `Tilt` to a negative value (e.g. `-30`) |
| Static angle ignored | `RotationAngle` and `Tilt` apply regardless of `EnableRotation`; set `RotationAngle="0"` for the old view |
| `SelectionMode` not found | Use `EnableSelection` on `SfCircularChart3D` |
| Doughnut shows as pie | Set `InnerRadius` above `"0%"` |
| `SfChart3DSeries` tags rejected | Use `CircularChart3D*` tags, not `Chart3D*` |
| Axes/`Chart3DPrimaryXAxis` inside it | Not supported; circular chart has no axes |
