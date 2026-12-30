# Smart Labels Reference

This reference gives the full behaviour of Smart Labels on cartesian series in the Vue 3 Chart.

## How Relocation Works

The series type decides which setting relocates its labels.

| Series | Setting that relocates labels | Result |
|--------|-------------------------------|--------|
| `StackingColumn`, `StackingColumn100`, `StackingBar`, `StackingBar100` | `labelIntersectAction` set to `RelocateVertically` or `RelocateHorizontally`. `enableSmartLabels` is not required. | Overlapping labels move in the chosen direction. |
| Other cartesian series | `enableSmartLabels` set to `true` on the chart. | The chart searches for a free position around the point, whatever the `labelIntersectAction` value. |

- On the four stacking types, `enableSmartLabels: true` also relocates overlapping labels. They move horizontally unless `labelIntersectAction` is `RelocateVertically`.
- On other series, `RelocateVertically` and `RelocateHorizontally` do not move labels unless `enableSmartLabels` is `true`.
- `enableSmartLabels` requires version 35.2.12 or later. Relocation on the stacking types requires 35.1.37 or later.

## How Placement Works

These rules apply to series other than the four stacking types when `enableSmartLabels` is `true`.

A data label first tries its default position. If that position is free, the label stays there.

If the default position collides with another label or series element, the chart searches these positions in order, with a growing offset:

1. Top
2. Bottom
3. Left
4. Right
5. Outer
6. Inner

The first free position wins. A label with no free position is not drawn.

## Connector Lines

A relocated label gets a connector line to its point when the gap between the label and the point is more than 12 px. A label that stays at its default position gets no connector.

Style the connector with `smartLabelSettings.connectorLineStyle`:

```javascript
smartLabelSettings: {
  connectorLineStyle: { color: "#666666", width: 1, dashArray: "4,2" }
}
```

To hide connectors, set the colour to `'transparent'` or the width to `0`.

The pointer at the end of the connector is set by `pointerShape`:

- `'Arrow'` (default): draws an arrow head at the point end.
- `'None'`: draws no arrow head.

## Label Shapes

When `background` or `border.color` is set, the label is drawn as a shape. The shape adds 4 px of padding around the text. The default `border.width` is `1`.

```javascript
smartLabelSettings: {
  background: "#fff3cd",
  border: { color: "#856404", width: 1 }
}
```

## labelIntersectAction Values

| Value | Behaviour |
|-------|-----------|
| `None` | Overlapping labels are all drawn. |
| `Hide` | Default. A label that overlaps another label is not drawn. |
| `Rotate90` | Overlapping labels are rotated by 90 degrees. |
| `RelocateVertically` | Moves overlapping labels up or down on the stacking column and bar types. |
| `RelocateHorizontally` | Moves overlapping labels left or right on the stacking column and bar types. |

When `enableSmartLabels` is `true`, every other cartesian series uses the [placement rules](#how-placement-works) instead of this value.

For horizontal relocation, set `pointerShape` to `'None'` when the connector would look odd.

```javascript
marker: {
  dataLabel: {
    visible: true,
    position: "Top",
    labelIntersectAction: "RelocateHorizontally",
    smartLabelSettings: { pointerShape: "None" }
  }
}
```

## Offset

`smartLabelSettings.offset` takes a value from `0` to `1`. The default is `0.5`. It applies to `RelocateVertically`. Horizontal relocation uses an effective offset of `0`. Lower values keep labels closer to the point.

## Series Overlap

`smartLabelSettings.seriesOverlapAction` controls labels that cover other series:

- `'None'` (default): labels can overlap other series.
- `'Hide'`: a label that overlaps any series element is hidden. The column or bar of the label's own point is not counted.

```javascript
smartLabelSettings: { seriesOverlapAction: "Hide" }
```

## Range Series

For these series, the upper label goes above the range and the lower label goes below it:

- `RangeArea`
- `SplineRangeArea`
- `RangeStepArea`
- `RangeColumn`

On an inverted axis, the top and bottom sides swap.

## Stacking, Polar and Accumulation Charts

- `StackingColumn`, `StackingColumn100`, `StackingBar`, `StackingBar100`: use `labelIntersectAction` to relocate their labels. See [How Relocation Works](#how-relocation-works).
- `PolarRadar` charts do not relocate labels.

Accumulation charts (pie, funnel, pyramid) have their own `enableSmartLabels` setting. Its default is `true`. Their docs cover it.

## Highlight, Selection, and Data Updates

In Point and Cluster highlight or selection modes, Smart Labels with shapes respond to the highlight or selection.

`addPoint`, `removePoint`, and `setData` re-place pending labels after the chart redraws. No extra call is needed.

## Example: Dense Column Chart

```vue
<template>
  <ejs-chart
    :title="title"
    :primaryXAxis="primaryXAxis"
    :primaryYAxis="primaryYAxis"
    :enableSmartLabels="true"
  >
    <e-series-collection>
      <e-series
        :dataSource="data"
        xName="x"
        yName="y"
        type="Column"
        :marker="marker"
      />
    </e-series-collection>
  </ejs-chart>
</template>

<script>
import {
  ChartComponent as EjsChart,
  SeriesCollectionDirective as ESeriesCollection,
  SeriesDirective as ESeries,
  ColumnSeries,
  Category,
  DataLabel
} from "@syncfusion/ej2-vue-charts";

export default {
  components: {
    "ejs-chart": EjsChart,
    "e-series-collection": ESeriesCollection,
    "e-series": ESeries
  },
  provide: {
    chart: [ColumnSeries, Category, DataLabel]
  },
  data() {
    return {
      title: "Dense Labels",
      data: [
        { x: "Jan", y: 40 }, { x: "Feb", y: 42 }, { x: "Mar", y: 41 },
        { x: "Apr", y: 44 }, { x: "May", y: 43 }
      ],
      primaryXAxis: { valueType: "Category" },
      primaryYAxis: { minimum: 0, maximum: 60 },
      marker: {
        dataLabel: {
          visible: true,
          position: "Top",
          labelIntersectAction: "RelocateVertically",
          smartLabelSettings: {
            offset: 0.5,
            connectorLineStyle: { color: "#999999", width: 1 }
          }
        }
      }
    };
  }
};
</script>
```
