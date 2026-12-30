# Chart Smart Labels Reference (ASP.NET MVC)

This reference covers the settings, placement rules and series support for Smart Labels.

## Contents

- [Enable Smart Labels](#enable-smart-labels)
- [How Relocation Works](#how-relocation-works)
- [Intersect Actions](#intersect-actions)
- [Smart Label Settings](#smart-label-settings)
- [Placement Rules](#placement-rules)
- [Range Series](#range-series)
- [Supported Series](#supported-series)
- [Dynamic Data](#dynamic-data)
- [Common Mistakes](#common-mistakes)

## Enable Smart Labels

`EnableSmartLabels` is a chart level setting. The default is `false`.

```cshtml
@Html.EJS().Chart("chart")
    .EnableSmartLabels(true)
    .Series(series => series
        .DataSource(ViewBag.DataSource)
        .XName("X").YName("Y")
        .Type(Syncfusion.EJ2.Charts.ChartSeriesType.Column)
        .Marker(m => m.DataLabel(label => label
            .Visible(true)))
        .Add())
    .Render()
```

## How Relocation Works

The series type decides which setting relocates its labels.

| Series | Setting that relocates labels | Result |
|--------|-------------------------------|--------|
| `StackingColumn`, `StackingColumn100`, `StackingBar`, `StackingBar100` | `LabelIntersectAction` set to `RelocateVertically` or `RelocateHorizontally`. `EnableSmartLabels` is not required. | Overlapping labels move in the chosen direction. |
| Other cartesian series | `EnableSmartLabels` set to `true` on the chart. | The chart searches for a free position around the point, whatever the `LabelIntersectAction` value. |

- On the four stacking types, `EnableSmartLabels: true` also relocates overlapping labels. They move horizontally unless `LabelIntersectAction` is `RelocateVertically`.
- On other series, `RelocateVertically` and `RelocateHorizontally` do not move labels unless `EnableSmartLabels` is `true`.
- `EnableSmartLabels` requires version 35.2.12 or later. Relocation on the stacking types requires 35.1.37 or later.

## Intersect Actions

Set `LabelIntersectAction` on `Marker.DataLabel`. It takes a `DataLabelIntersectAction` enum value.

| Value | Behaviour |
|-------|-----------|
| `None` | Overlapping labels are all drawn. |
| `Hide` | Default. A label that overlaps another label is not drawn. |
| `Rotate90` | Overlapping labels are rotated by 90 degrees. |
| `RelocateVertically` | Moves overlapping labels up or down on the stacking column and bar types. |
| `RelocateHorizontally` | Moves overlapping labels left or right on the stacking column and bar types. |

When `EnableSmartLabels` is `true`, every other cartesian series uses the [placement rules](#placement-rules) instead of this value.

## Smart Label Settings

Set these on `Marker.DataLabel.SmartLabelSettings`.

| Property | Type | Default | Notes |
|----------|------|---------|-------|
| `Background` | string | `null` | Label background colour. A value makes the label a shape |
| `Border` | color, width | width `1` | Border of the label shape |
| `ConnectorLineStyle` | color, width, dashArray | — | Connector line style. Set colour `transparent` or width `0` to hide the connector |
| `PointerShape` | `RelocatePointerShape` | `Arrow` | `Arrow` or `None` |
| `Offset` | number, 0 to 1 | `0.5` | Used by `RelocateVertically` only |
| `SeriesOverlapAction` | `SeriesOverlapAction` | `None` | `Hide` hides a label that overlaps any series element. The point's own column or bar is excluded |

Example:

```cshtml
.Marker(m => m.DataLabel(label => label
    .Visible(true)
    .LabelIntersectAction(Syncfusion.EJ2.Charts.DataLabelIntersectAction.RelocateVertically)
    .SmartLabelSettings(sl => sl
        .Background("#ffffff")
        .Border(b => b.Color("#888888").Width(1))
        .ConnectorLineStyle(c => c.Color("#888888").Width(1))
        .PointerShape(Syncfusion.EJ2.Charts.RelocatePointerShape.Arrow)
        .Offset(0.5)
        .SeriesOverlapAction(Syncfusion.EJ2.Charts.SeriesOverlapAction.Hide))))
```

## Placement Rules

These rules apply to series other than the four stacking types when `EnableSmartLabels` is `true`.

1. The label keeps its default position when that position is free.
2. Otherwise the engine searches these positions in order, with growing offsets: Top, Bottom, Left, Right, Outer, Inner.
3. A relocated label gets a connector line when the gap between the label and its point is more than 12 px.
4. A label with a background or border colour is drawn as a shape with 4 px of padding.
5. A label with no free position is not drawn.

## Range Series

For `RangeArea`, `SplineRangeArea`, `RangeStepArea` and `RangeColumn`:

- The upper label is placed above the range.
- The lower label is placed below the range.
- On an inverted axis the two sides swap.

## Supported Series

| Series | How labels relocate |
|--------|---------------------|
| Line, Spline, Column, Bar, Area, Range types, Scatter, Bubble and other cartesian series | `EnableSmartLabels` |
| `StackingColumn`, `StackingColumn100`, `StackingBar`, `StackingBar100` | `LabelIntersectAction` with a relocate value |
| PolarRadar charts | Not supported |

Pie, funnel and pyramid charts have their own `EnableSmartLabels` setting (default `true`). That setting is out of scope here.

## Dynamic Data

`addPoint`, `removePoint` and `setData` re-place pending labels after the redraw, so labels stay collision free after data changes.

## Common Mistakes

- Setting a relocate value on a Line, Column or other non-stacking series but leaving `EnableSmartLabels` at `false`.
- Expecting `Offset` to change horizontal relocation. It does not.
- Expecting `EnableSmartLabels` alone to move stacking labels vertically. Set `LabelIntersectAction` to `RelocateVertically`.
- Hiding connectors by setting only the opacity. Use a `transparent` colour or width `0`.
