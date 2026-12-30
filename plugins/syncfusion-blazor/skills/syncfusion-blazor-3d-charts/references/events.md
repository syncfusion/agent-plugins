# Events in Syncfusion Blazor 3D Charts (`SfChart3D`)

All 3D chart events are declared as `[Parameter]` properties **directly on `SfChart3D`**. There is no `Chart3DEvents` wrapper component and no `On` prefix: the parameter is named `Created`, `SeriesRendering`, `PointClick`, and so on. Every handler type is `System.Action<TArgs>` (not `EventCallback<T>`), so handlers are synchronous methods. `PrintCompleted` is a plain `Action`.

Events for `SfCircularChart3D` are listed in [circular-chart-3d.md](circular-chart-3d.md).

## Table of Contents
- [Event index](#event-index)
- [Base args: Chart3DEventArgs](#base-args-chart3deventargs)
- [Lifecycle and size](#lifecycle-and-size)
- [Rendering events (cancel or modify)](#rendering-events-cancel-or-modify)
- [Interaction events](#interaction-events)
- [Mouse events](#mouse-events)
- [Export and print events](#export-and-print-events)
- [Event args members](#event-args-members)
- [Troubleshooting](#troubleshooting)

## Event index

| Parameter | Handler type | Fires when |
|---|---|---|
| `Created` | `Action<Chart3DCreatedEventArgs>` | Chart finished rendering |
| `SizeChanged` | `Action<Chart3DResizedEventArgs>` | Chart is resized |
| `AxisRangeRendered` | `Action<Chart3DAxisRangeRenderedEventArgs>` | After each axis range is calculated |
| `AxisLabelRendering` | `Action<Chart3DAxisLabelRenderEventArgs>` | Before each axis label renders |
| `SeriesRendering` | `Action<Chart3DSeriesRenderEventArgs>` | Before each series renders |
| `PointRendering` | `Action<Chart3DPointRenderEventArgs>` | Before each point renders |
| `DataLabelRendering` | `Action<Chart3DTextRenderEventArgs>` | Before each data label renders |
| `LegendItemRendering` | `Action<Chart3DLegendRenderEventArgs>` | Before each legend item renders |
| `TooltipRendering` | `Action<Chart3DTooltipRenderEventArgs>` | Before the tooltip shows |
| `PointClick` | `Action<Chart3DPointClickEventArgs>` | A point is clicked |
| `LegendClick` | `Action<Chart3DLegendClickEventArgs>` | A legend item is clicked |
| `SelectionChanged` | `Action<Chart3DSelectionChangedEventArgs>` | Selection changes |
| `MouseClick` / `MouseDown` / `MouseUp` / `MouseMove` | `Action<Chart3DMouseEventArgs>` | Pointer events on the chart |
| `ExportCompleted` | `Action<Chart3DExportedEventArgs>` | `ExportAsync` finished |
| `PrintCompleted` | `Action` | `PrintAsync` finished |

## Base args: Chart3DEventArgs

All args classes derive from `Chart3DEventArgs`: `Cancel` (bool, settable) and `Name` (string, read-only). Setting `Cancel = true` in a `*Rendering` event skips that element (for example hides an axis label or legend item).

## Lifecycle and size

```razor
@using Syncfusion.Blazor.Chart3D

<SfChart3D Title="Lifecycle" Created="@OnCreated" SizeChanged="@OnSizeChanged">
    <Chart3DPrimaryXAxis ValueType="Syncfusion.Blazor.Chart3D.ValueType.Category"></Chart3DPrimaryXAxis>
    <Chart3DSeriesCollection>
        <Chart3DSeries DataSource="@Data" XName="Month" YName="Sales" Type="Chart3DSeriesType.Column"></Chart3DSeries>
    </Chart3DSeriesCollection>
</SfChart3D>

@code {
    public record SalesInfo(string Month, double Sales);
    List<SalesInfo> Data = new() { new("Jan", 35), new("Feb", 28), new("Mar", 34) };

    void OnCreated(Chart3DCreatedEventArgs args) => Console.WriteLine("Created");
    void OnSizeChanged(Chart3DResizedEventArgs args) =>
        Console.WriteLine($"{args.PreviousSize.Width} -> {args.CurrentSize.Width}");
}
```

## Rendering events (cancel or modify)

```razor
<SfChart3D Title="Rendering events"
           PointRendering="@OnPointRendering"
           AxisLabelRendering="@OnAxisLabel"
           DataLabelRendering="@OnDataLabel"
           LegendItemRendering="@OnLegendItem"
           TooltipRendering="@OnTooltip">
    @* axes, series ... *@
</SfChart3D>

@code {
    void OnPointRendering(Chart3DPointRenderEventArgs args)
    {
        if (args.Point.YValue > 30) args.Fill = "#E74C3C";   // Fill is settable
    }
    void OnAxisLabel(Chart3DAxisLabelRenderEventArgs args)
    {
        args.Text = args.Text + "!";                          // Text is settable
    }
    void OnDataLabel(Chart3DTextRenderEventArgs args) => args.Color = "#222";
    void OnLegendItem(Chart3DLegendRenderEventArgs args) => args.Text = args.Text.ToUpper();
    void OnTooltip(Chart3DTooltipRenderEventArgs args) => args.HeaderText = "Details";
}
```

`SeriesRendering` exposes `Fill` (settable), `Series`, and `Data`.

## Interaction events

```razor
<SfChart3D SelectionMode="Syncfusion.Blazor.Chart3D.SelectionMode.Point"
           PointClick="@OnPointClick" LegendClick="@OnLegendClick" SelectionChanged="@OnSelection">
    <Chart3DLegendSettings Visible="true"></Chart3DLegendSettings>
    @* ... *@
</SfChart3D>

@code {
    void OnPointClick(Chart3DPointClickEventArgs args) =>
        Console.WriteLine($"Series {args.SeriesIndex}, point {args.PointIndex}, right-click: {args.IsRightClick}");
    void OnLegendClick(Chart3DLegendClickEventArgs args) => Console.WriteLine(args.LegendText);
    void OnSelection(Chart3DSelectionChangedEventArgs args) =>
        Console.WriteLine($"{args.SelectedDataValues.Count} selected");
}
```

## Mouse events

`MouseClick`, `MouseDown`, `MouseUp` and `MouseMove` give `Chart3DMouseEventArgs` with `MouseX`, `MouseY` and `ID`.

## Export and print events

```razor
<SfChart3D @ref="chart" ExportCompleted="@OnExported" PrintCompleted="@OnPrinted"> ... </SfChart3D>
@code {
    SfChart3D chart;
    void OnExported(Chart3DExportedEventArgs args) => Console.WriteLine(args.DataUrl);
    void OnPrinted() => Console.WriteLine("Printed");
}
```

`Base64` is populated when `ExportAsync(..., isBase64: true)` is used. See [print-export.md](print-export.md).

## Event args members

| Class | Members |
|---|---|
| `Chart3DEventArgs` | `Cancel`, `Name` |
| `Chart3DCreatedEventArgs` | (none beyond base) |
| `Chart3DResizedEventArgs` | `CurrentSize`, `PreviousSize` (read-only `Size`) |
| `Chart3DAxisRangeRenderedEventArgs` | `Minimum`, `Maximum`, `Interval` (settable), `Bounds`, `AxisName` |
| `Chart3DAxisLabelRenderEventArgs` | `Axis`, `Text`, `Value`, `LabelStyle` (`Chart3DEventFont`) |
| `Chart3DSeriesRenderEventArgs` | `Fill`, `Data`, `Series` |
| `Chart3DPointRenderEventArgs` | `Fill`, `Point` (`Chart3DPoint`), `Series` |
| `Chart3DTextRenderEventArgs` | `Series`, `Point`, `Location`, `Text`, `Color`, `Border` (`Chart3DEventBorder`), `Font` (`Chart3DEventFont`), `Template` (`RenderFragment<Chart3DDataPointInfo>`), `SeriesIndex` |
| `Chart3DLegendRenderEventArgs` | `Text`, `Fill`, `Shape` (`LegendShape`) |
| `Chart3DTooltipRenderEventArgs` | `Data` (`Chart3DDataPointInfo`), `HeaderText`, `Point`, `Series`, `Text`, `TextStyle` (`Chart3DEventFont`) |
| `Chart3DPointClickEventArgs` | `PageX`, `PageY`, `Point`, `PointIndex`, `Series`, `SeriesIndex`, `X`, `Y`, `IsRightClick` |
| `Chart3DLegendClickEventArgs` | `Chart`, `LegendShape`, `Series`, `LegendText` |
| `Chart3DSelectionChangedEventArgs` | `SelectedDataValues` (`List<PointXY>`) |
| `Chart3DMouseEventArgs` | `MouseX`, `MouseY`, `ID` |
| `Chart3DExportedEventArgs` | `DataUrl`, `Base64` |
| `Chart3DDataPointInfo` | `X`, `Y`, `PointIndex`, `PointText`, `PointX`, `PointY`, `SeriesIndex`, `SeriesName` |
| `Chart3DEventFont` | `Color`, `FontFamily`, `FontStyle`, `FontWeight`, `Opacity`, `Size`, `TextAlignment` |
| `Chart3DEventBorder` | `Color`, `Width` |

## Troubleshooting

| Symptom | Cause / fix |
|---|---|
| `OnCreated`, `OnPointClick`, `OnSeriesRender`, ... not found | These names do not exist. Use `Created`, `PointClick`, `SeriesRendering`. |
| Handler compile error with `EventCallback` | Handlers are `Action<T>`; use a `void` method (async handlers will not be awaited). |
| UI does not update after handler | `Action` handlers do not trigger a re-render; call `StateHasChanged()` in your component. |
| `PointClick` never fires | Check the chart has rendered series and the click is on a column; selection is separate (`SelectionMode`). |
| Setting `Cancel` has no effect | Only `*Rendering` events honour `Cancel`. |
