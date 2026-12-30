# Empty Points (null x and null y values)

This reference covers `series.emptyPointSettings` in the Vue Chart (Cartesian chart), including `xValueMode`, `xValueText` (EJ2 36.1.1) and how `mode: 'Drop'` removes categories.

## Table of Contents
- [Where the settings live](#where-the-settings-live)
- [Properties](#properties)
- [mode: empty y-values](#mode-empty-y-values)
- [xValueMode: empty x-values](#xvaluemode-empty-x-values)
- [How mode and xValueMode interact](#how-mode-and-xvaluemode-interact)
- [Category axis only](#category-axis-only)
- [mode Drop removes categories](#mode-drop-removes-categories)
- [Complete example](#complete-example)
- [Expected output](#expected-output)
- [Change settings at runtime](#change-settings-at-runtime)
- [Remove the settings](#remove-the-settings)
- [Common mistakes](#common-mistakes)
- [API links](#api-links)

---

## Where the settings live

All empty point settings are set per series on `emptyPointSettings` (type `EmptyPointSettingsModel`). They are not axis or chart properties.

```vue
<e-series :dataSource="data" type="Column" xName="month" yName="sales"
  :emptyPointSettings="emptyPoint"></e-series>
```

No extra module is needed for empty points. You still need the series module (for example `ColumnSeries`) and `Category` for a category axis.

## Properties

| Property | Type | Default | Description |
|---|---|---|---|
| `mode` | `EmptyPointMode` | `'Gap'` | How points whose **y** is `null`, `undefined` or `NaN` are handled: `'Gap'`, `'Zero'`, `'Drop'`, `'Average'`. |
| `xValueMode` | `EmptyXValueMode` | `'Gap'` | How points whose **x** is `null` or `undefined` are handled: `'Gap'`, `'Drop'`, `'Show'`. Category axis only. |
| `xValueText` | `string` | `''` | Axis label for null-x points. Used only when `xValueMode` is `'Show'`. |
| `fill` | `string` | `''` | Fill color of empty points. |
| `border` | `BorderModel` | `{ color: '', width: 0 }` | Border of empty points. |

## mode: empty y-values

| Value | Behaviour |
|---|---|
| `Gap` | Default. The point is not drawn and the series breaks there. |
| `Zero` | The point is drawn with y = 0. |
| `Drop` | The point is hidden and not joined to its neighbours. On a Category or DateTimeCategory axis the category can be removed, see [mode Drop removes categories](#mode-drop-removes-categories). |
| `Average` | The point is drawn with the average of the previous and next y-values. |

## xValueMode: empty x-values

| Value | Behaviour |
|---|---|
| `Gap` | Default, same as earlier versions. All null-x points share one blank category slot. The series breaks there and the points are not drawn. |
| `Drop` | Null-x points are removed. No category slot is created. |
| `Show` | Null-x points are drawn with their y-value in one category labelled with `xValueText`. All null-x points of that axis share this category. |

Details for `Show`:
- If `xValueText` is empty, the axis label is blank.
- The tooltip shows `xValueText` as the x-value. A shared tooltip lists every null-x point in that category.
- The point aria-label and `${point.x}` in `accessibility.accessibilityDescriptionFormat` use `xValueText`. If `xValueText` is empty, they show `null` or `undefined`.

## How mode and xValueMode interact

- With `xValueMode: 'Gap'` or `'Drop'`, `mode` does not apply to null-x points.
- With `xValueMode: 'Show'`, a null-x point whose y is also empty follows `mode`. Its `xValueText` category is kept, even with `mode: 'Drop'`.

## Category axis only

`xValueMode` and `xValueText` work only when `primaryXAxis.valueType` is `'Category'`.

- On Double, DateTime, DateTimeCategory and Logarithmic axes they are ignored. A null-x point is skipped and the line stays continuous.
- They are not available for Polar, Radar, Chart3D, AccumulationChart or StockChart.
- They are not available on technical indicators. In EJ2 36.1.1 `emptyPointSettings` exists on `Series` only.

## mode Drop removes categories

On a Category or DateTimeCategory axis, `mode: 'Drop'` works like this:

- The empty-y point is hidden and not joined to its neighbours.
- A category is removed from the axis only when **every** visible series with `mode: 'Drop'` on that axis is empty there. One valid value keeps the category.
- The remaining categories close up. No blank slot is left.
- For side-by-side Column, Bar, RangeColumn, StackingColumn and StackingBar series, the remaining columns in that category close the gap and are centred on it. A series with `Gap`, `Zero` or `Average` keeps its slot.
- Categories are not removed when the axis has `isIndexed: true`, in Polar or Radar series, or in StockChart.
- Switching back to `mode: 'Gap'` and calling `dataBind()` restores the categories.

## Complete example

Composition API (`<script setup>`), as used in this skill.

```vue
<template>
  <div>
    <button @click="setXValueMode('Gap')">Gap</button>
    <button @click="setXValueMode('Show')">Show</button>
    <button @click="setXValueMode('Drop')">Drop</button>
    <ejs-chart ref="chart" id="container" title="Monthly Sales"
      :primaryXAxis="primaryXAxis" :tooltip="tooltip">
      <e-series-collection>
        <e-series :dataSource="seriesData" type="Column" xName="month" yName="sales"
          name="Sales" :emptyPointSettings="emptyPoint"></e-series>
      </e-series-collection>
    </ejs-chart>
  </div>
</template>

<script setup>
import { provide, ref } from 'vue';
import {
  ChartComponent as EjsChart,
  SeriesCollectionDirective as ESeriesCollection,
  SeriesDirective as ESeries,
  ColumnSeries, Category, Tooltip
} from '@syncfusion/ej2-vue-charts';

const chart = ref(null);

const seriesData = [
  { month: 'Jan', sales: 35 },
  { month: null, sales: 28 },
  { month: 'Mar', sales: 34 },
  { month: 'Apr', sales: null },
  { month: 'May', sales: 40 }
];

// xValueMode works only on a Category axis
const primaryXAxis = { valueType: 'Category' };
const tooltip = { enable: true };

const emptyPoint = {
  mode: 'Drop',          // empty y (Apr) – category removed
  xValueMode: 'Show',    // null x – drawn in its own category
  xValueText: 'Unknown', // label of that category
  fill: '#e0e0e0'
};

const setXValueMode = (value) => {
  const instance = chart.value.ej2Instances;
  instance.series[0].emptyPointSettings.xValueMode = value;
  instance.dataBind();
};

provide('chart', [ColumnSeries, Category, Tooltip]);
</script>

<style>
#container {
  height: 350px;
}
</style>
```

## Expected output

Column series on a Category axis with the sample data above.

| mode | xValueMode | xValueText | Axis labels | Columns |
|---|---|---|---|---|
| Gap | Gap | – | Jan, (blank), Mar, Apr, May | Jan, Mar, May |
| Gap | Show | 'Unknown' | Jan, Unknown, Mar, Apr, May | Jan, Unknown(28), Mar, May |
| Gap | Drop | – | Jan, Mar, Apr, May | Jan, Mar, May |
| Drop | Show | 'Unknown' | Jan, Unknown, Mar, May | Jan, Unknown(28), Mar, May |

## Change settings at runtime

Change the property on the series and call `dataBind()`. The categories are rebuilt.

```js
const instance = chart.value.ej2Instances;
instance.series[0].emptyPointSettings.xValueMode = 'Drop';
instance.dataBind();
```

`addPoint` and `removePoint` also work with null-x points.

## Remove the settings

To go back to the default behaviour, set the values back to their defaults (or remove `:emptyPointSettings` from the series):

```js
const instance = chart.value.ej2Instances;
instance.series[0].emptyPointSettings.mode = 'Gap';
instance.series[0].emptyPointSettings.xValueMode = 'Gap';
instance.series[0].emptyPointSettings.xValueText = '';
instance.dataBind();
```

Switching `mode` back to `'Gap'` restores categories removed by `mode: 'Drop'`.

## Common mistakes

| Mistake | Fix |
|---|---|
| Setting `xValueMode` on the axis or on the series root | Set it inside `emptyPointSettings` of the series. |
| Using a Double, DateTime, DateTimeCategory or Logarithmic axis | `xValueMode` and `xValueText` are ignored; use `valueType: 'Category'`. |
| Setting `xValueText` without `xValueMode: 'Show'` | `xValueText` is used only with `xValueMode: 'Show'`. |
| Forgetting the `Category` module | Add `Category` to `provide('chart', [...])`. |
| Writing `:emptyPointSetting` (singular) | The property is `emptyPointSettings`. |

## API links

- [EmptyPointSettingsModel](https://ej2.syncfusion.com/vue/documentation/api/chart/emptyPointSettingsModel/) (`#mode`, `#fill`, `#border`; `xValueMode` and `xValueText` are not yet listed there)
- [EmptyPointMode](https://ej2.syncfusion.com/vue/documentation/api/chart/emptyPointMode/)
- [SeriesModel.emptyPointSettings](https://ej2.syncfusion.com/vue/documentation/api/chart/seriesModel/#emptypointsettings)
- [AxisModel.valueType](https://ej2.syncfusion.com/vue/documentation/api/chart/axisModel/#valuetype)
