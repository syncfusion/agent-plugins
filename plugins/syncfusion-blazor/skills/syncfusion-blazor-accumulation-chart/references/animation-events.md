# Animation, Events, Selection and Highlighting

## Table of Contents

- [Animation](#animation)
- [Events](#events)
- [Event Arguments](#event-arguments)
- [Event Examples](#event-examples)
- [Selection](#selection)
- [Highlighting](#highlighting)
- [Drill Down](#drill-down)
- [Troubleshooting](#troubleshooting)

**Setup:** `@using Syncfusion.Blazor.Charts` (package `Syncfusion.Blazor.Charts`; `builder.Services.AddSyncfusionBlazor();` — see [getting-started.md](getting-started.md)).

## Animation

| Member | Type | Default | Effect |
|--------|------|---------|--------|
| `SfAccumulationChart.EnableAnimation` | bool | `true` | Enables chart animation |
| `AccumulationChartAnimation.Enable` | bool | `true` | Series animation on/off |
| `AccumulationChartAnimation.Duration` | double (ms) | `1000` | Animation length |
| `AccumulationChartAnimation.Delay` | double (ms) | `0` | Delay before start |
| `SfAccumulationChart.Refresh(bool shouldAnimate = true)` | method (`async void`) | – | Redraws; pass `false` to skip animation |

```razor
<SfAccumulationChart @ref="ChartRef">
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries DataSource="@Data" XName="X" YName="Y">
            <AccumulationChartAnimation Enable="true" Duration="1500" Delay="0" />
        </AccumulationChartSeries>
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>
<button @onclick="@(() => ChartRef.Refresh(false))">Refresh without animation</button>

@code {
    SfAccumulationChart ChartRef;
}
```

## Events

Events are `Action<T>` parameters of `AccumulationChartEvents`, a child of `SfAccumulationChart`.

| Event | Args type | Fires |
|-------|-----------|-------|
| `Loaded` | `AccumulationLoadedEventArgs` | After the chart renders |
| `SizeChanged` | `AccumulationResizeEventArgs` | On resize (`CurrentSize`, `PreviousSize`) |
| `OnPointClick` | `AccumulationPointEventArgs` | A point is clicked |
| `OnPointRender` | `AccumulationPointRenderEventArgs` | Before each point renders |
| `OnDataLabelRender` | `AccumulationTextRenderEventArgs` | Before each data label renders |
| `OnLegendItemRender` | `AccumulationLegendRenderEventArgs` | Before each legend item renders |
| `OnLegendClick` | `AccumulationLegendClickEventArgs` | A legend item is clicked |
| `OnSelectionChanged` | `AccumulationSelectionCompleteEventArgs` | Selection completes |
| `TooltipRender` | `TooltipRenderEventArgs` | Before a tooltip shows |
| `Exporting` | `ChartExportEventArgs` | Export starts |
| `OnExportComplete` | `ExportEventArgs` | Export finished |
| `OnPrintComplete` | `Action` (no args) | Print finished |

## Event Arguments

| Args | Members |
|------|---------|
| All render/click args (`AccumulationRenderingEventArgs`) | `Cancel` (bool), `Name` (string) |
| `AccumulationPointEventArgs` | `Point` (`AccumulationPoints`), `PointIndex`, `SeriesIndex`, `X`, `Y`, `PageX`, `PageY`, `IsRightClick` |
| `AccumulationPointRenderEventArgs` | `Series`, `Point`, `Fill` (string), `Border` (`ChartCommonBorder`), `LinearGradient`, `RadialGradient` |
| `AccumulationTextRenderEventArgs` | `Series`, `Point`, `Text`, `Color`, `Border`, `Font` (`ChartCommonFont`) |
| `AccumulationLegendRenderEventArgs` | `Text`, `Fill`, `Shape` (`LegendShape`) |
| `AccumulationLegendClickEventArgs` | `Chart`, `LegendShape`, `Point`, `LegendText`, `Cancel` |
| `AccumulationSelectionCompleteEventArgs` | `SelectedDataValues` (`List<AccumulationPoint>`: `X`, `Y`, `SeriesIndex`, `PointIndex`) |
| `AccumulationResizeEventArgs` | `CurrentSize`, `PreviousSize` |
| `TooltipRenderEventArgs` | `Text`, `HeaderText`, `Data` (`PointInfo`), `Point`, `Series`, `Cancel` |
| `ChartExportEventArgs` | `Width`, `Height`, `Workbook` (XLSX/CSV), `Cancel` |
| `ExportEventArgs` | `DataUrl`, `Base64` |

`AccumulationPoints` exposes `X`, `Y`, `Index`, `Percentage`, `Color`, `Text`, `Label`, `Visible`.

## Event Examples

```razor
<SfAccumulationChart>
    <AccumulationChartEvents OnPointClick="PointClicked" OnPointRender="PointRender"
                             OnDataLabelRender="LabelRender" OnLegendClick="LegendClicked" />
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries DataSource="@Data" XName="X" YName="Y">
            <AccumulationDataLabelSettings Visible="true" />
        </AccumulationChartSeries>
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>

@code {
    void PointClicked(AccumulationPointEventArgs args) => Console.WriteLine($"{args.Point.X}: {args.Point.Y}");
    void PointRender(AccumulationPointRenderEventArgs args) { if (args.Point.Y < 10) args.Fill = "#ef4444"; }
    void LabelRender(AccumulationTextRenderEventArgs args) => args.Text = $"{args.Point.X} ({args.Point.Percentage}%)";
    void LegendClicked(AccumulationLegendClickEventArgs args) { if (args.LegendText == "Safari") args.Cancel = true; }
}
```

Per-point gradients: set `args.LinearGradient` / `args.RadialGradient` in `OnPointRender` (see [customization-styling.md](customization-styling.md)).

## Selection

| Member | On | Type | Default | Effect |
|--------|----|------|---------|--------|
| `SelectionMode` | `SfAccumulationChart` | `AccumulationSelectionMode` (`None`, `Point`) | `None` | Click selects a point |
| `IsMultiSelect` | `SfAccumulationChart` | bool | `false` | Multiple points; needs `SelectionMode=Point` |
| `SelectionPattern` | `SfAccumulationChart` | `SelectionPattern` | `None` | Pattern on selected points |
| `SelectedDataIndexes` | `SfAccumulationChart` | `List<AccumulationChartSelectedDataIndex>` | empty | Initial selection (`Series`, `Point` indexes); hidden from IntelliSense |
| `AccumulationChartSelectedDataIndexes` / `AccumulationChartSelectedDataIndex` | child components | – | – | Declarative initial selection |
| `AccumulationChartSeries.SelectionStyle` | series | string | empty | Custom style for selected points (CSS class) |
| `OnSelectionChanged` | events | – | – | Selection result |

`SelectionPattern` values: `None`, `Chessboard`, `Dots`, `DiagonalForward`, `Crosshatch`, `Pacman`, `DiagonalBackward`, `Grid`, `Turquoise`, `Star`, `Triangle`, `Circle`, `Tile`, `HorizontalDash`, `VerticalDash`, `Rectangle`, `Box`, `VerticalStripe`, `HorizontalStripe`, `Bubble`.

```razor
<SfAccumulationChart SelectionMode="AccumulationSelectionMode.Point" IsMultiSelect="true"
                     SelectionPattern="SelectionPattern.Dots">
    <AccumulationChartEvents OnSelectionChanged="Selected" />
    <AccumulationChartSelectedDataIndexes>
        <AccumulationChartSelectedDataIndex Series="0" Point="1" />
    </AccumulationChartSelectedDataIndexes>
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries DataSource="@Data" XName="X" YName="Y" />
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>

@code {
    void Selected(AccumulationSelectionCompleteEventArgs args) => Console.WriteLine(args.SelectedDataValues.Count);
}
```

## Highlighting

| Member | On | Type | Default | Effect |
|--------|----|------|---------|--------|
| `HighlightMode` | chart | `AccumulationSelectionMode` | `None` | `Point` highlights the hovered point |
| `HighlightPattern` | chart | `SelectionPattern` | `None` | Pattern on highlighted point |
| `HighlightColor` | chart | string (CSS color) | empty | Hover color; applies only with a `HighlightMode` |
| `AccumulationChartLegendSettings.EnableHighlight` | legend | bool | `false` | Hovering a legend item highlights its point |
| `AccumulationChartTooltipSettings.EnableHighlight` | tooltip | bool | `false` | Highlights the hovered point from the tooltip |
| `EnableBorderOnMouseMove` | chart | bool | `true` | Border on hovered point |

```razor
<SfAccumulationChart HighlightMode="AccumulationSelectionMode.Point"
                     HighlightPattern="SelectionPattern.Crosshatch" HighlightColor="#2563eb">
    <AccumulationChartLegendSettings EnableHighlight="true" />
    <AccumulationChartSeriesCollection>
        <AccumulationChartSeries DataSource="@Data" XName="X" YName="Y" />
    </AccumulationChartSeriesCollection>
</SfAccumulationChart>
```

## Drill Down

Drill Down is not supported. To emulate it, swap `DataSource` in `OnPointClick`:

```razor
@code {
    List<Item> Current = Root;
    void PointClicked(AccumulationPointEventArgs args) => Current = Children[args.Point.X.ToString()];
}
```

## Troubleshooting

- Selection does nothing: `SelectionMode` is `None` by default; set `AccumulationSelectionMode.Point`.
- Several points cannot be selected: set `IsMultiSelect="true"` (only effective with `SelectionMode=Point`).
- `HighlightColor` ignored: needs `HighlightMode` other than `None`.
- Legend click does not hide a point: check `ToggleVisibility` ([legend.md](legend.md)) and that `OnLegendClick` does not set `Cancel`.
- Selection/highlight/center-label hover updates need an interactive render mode.
