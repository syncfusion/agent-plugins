# WebGL Boost Reference

This reference covers the WebGL Boost module in the Vue 3 Chart.

> WebGL Boost requires version 36.1.28 or later of `@syncfusion/ej2-vue-charts`.

## Module Injection

The Boost module is exported from the chart package. Inject it with the other chart modules through `provide`:

```javascript
import { ChartComponent, LineSeries, Boost } from "@syncfusion/ej2-vue-charts";

export default {
  provide: {
    chart: [LineSeries, Boost]
  }
};
```

## Quick Start

```vue
<template>
  <ejs-chart
    :title="title"
    :primaryXAxis="primaryXAxis"
    :primaryYAxis="primaryYAxis"
    :boostSettings="boostSettings"
    @boostStateChanged="onBoostStateChanged"
    @boostFallback="onBoostFallback"
  >
    <e-series-collection>
      <e-series
        :dataSource="data"
        xName="x"
        yName="y"
        type="Line"
        name="Samples"
        :boostThreshold="5000"
      />
    </e-series-collection>
  </ejs-chart>
</template>

<script>
import {
  ChartComponent as EjsChart,
  SeriesCollectionDirective as ESeriesCollection,
  SeriesDirective as ESeries,
  LineSeries,
  Boost
} from "@syncfusion/ej2-vue-charts";

export default {
  components: {
    "ejs-chart": EjsChart,
    "e-series-collection": ESeriesCollection,
    "e-series": ESeries
  },
  provide: {
    chart: [LineSeries, Boost]
  },
  data() {
    const data = Array.from({ length: 200000 }, (_, i) => ({
      x: i,
      y: Math.sin(i / 500) + Math.random() * 0.2
    }));
    return {
      title: "WebGL Boost",
      data,
      primaryXAxis: { valueType: "Double" },
      primaryYAxis: {},
      boostSettings: { enable: true, seriesThreshold: 50, useGPUTranslation: true },
    };
  },
  methods: {
    onBoostStateChanged(args) {
      console.log(args.series.name, args.isBoosted, args.reason);
    },
    onBoostFallback(args) {
      console.warn(args.reason, args.message);
    }
  }
};
</script>
```

## Enabling Boost

Boost starts only when `boostSettings.enable` is `true`:

```javascript
boostSettings: {
  enable: true,
  seriesThreshold: 50,
  useGPUTranslation: true,
  chunkSize: 3000,
  pixelRatio: null
}
```

| Property | Default | Meaning |
|----------|---------|---------|
| `enable` | `false` | Turns WebGL on. |
| `seriesThreshold` | `50` | When the chart has this many boostable series, all of them boost. |
| `useGPUTranslation` | `true` | Uses the fast GPU path for Line and Scatter series. |
| `chunkSize` | `3000` | Points built into the hover index per frame. A value of `0` or less uses `3000`. |
| `pixelRatio` | `null` | Canvas pixel ratio. `null` uses `window.devicePixelRatio`. |

## Series Threshold

Each series has its own `boostThreshold`. The default is `5000`. A series boosts when its point count reaches the threshold. Set `boostThreshold` to `0` to keep one series on SVG:

```vue
<e-series :dataSource="data" xName="x" yName="y" type="Line" :boostThreshold="0" />
```

A series can also boost when the chart-level `seriesThreshold` is met, even if its own point count is below `boostThreshold`.

## Boostable Series Types

- Line, StepLine, Spline
- Scatter
- Column, Bar
- Area, StepArea, SplineArea
- RangeColumn, Hilo, RangeArea, RangeStepArea, SplineRangeArea
- Bubble
- Candle, HiloOpenClose
- Histogram, Waterfall, Pareto
- StackingColumn, StackingColumn100, StackingBar, StackingBar100
- StackingArea, StackingArea100, StackingStepArea
- StackingLine, StackingLine100
- MultiColoredLine, MultiColoredArea

## Series and Features That Stay on SVG

These do not boost. The chart draws them as SVG:

- Trendlines and technical indicators
- Stock charts
- `enableCanvas`
- `PolarRadar` charts
- `pointColorMapping`
- Visible marker data labels
- `showNormalDistribution`
- Category, datetime-category, and logarithmic x-axes
- Y-axes that are not Double
- Some drag and error-bar cases

## Features That Work on Boosted Series

- Hover, tooltip, and crosshair
- Selection and highlight
- Legend selection
- Point drag

Export and print include the WebGL snapshot.

## Level of Detail

Level of detail applies only to Line series that meet all of these conditions:

- The data is sorted by x.
- The data has no gaps.
- The series has at least 20000 rows.

## State Events

`boostStateChanged` fires when a series changes between boosted and SVG. Its arguments are `series`, `isBoosted`, and `reason`.

| Reason | Meaning |
|--------|---------|
| `Disabled` | `boostSettings.enable` is `false`. |
| `UnsupportedFeature` | A feature on the series keeps it on SVG. |
| `BelowThreshold` | The series point count is below `boostThreshold`. |
| `Threshold` | The series point count reached `boostThreshold`. |
| `SeriesThreshold` | The chart-level `seriesThreshold` was met. |
| `NoWebGL` | WebGL is not available in the browser. |
| `ContextLost` | The WebGL context was lost. |
| `GPUMemory` | The data exceeds the GPU memory budget. Fewer points are drawn. |

```javascript
onBoostStateChanged(args) {
  console.log(args.series.name, args.isBoosted, args.reason);
}
```

## Fallback Events

`boostFallback` fires when the chart falls back to SVG, or when it draws fewer points to stay within the GPU memory budget. Its arguments are `reason` and `message`.

| Reason | Meaning |
|--------|---------|
| `NoWebGL` | WebGL is missing. |
| `ContextLost` | The WebGL context was lost. |
| `GPUMemory` | The data exceeds the GPU memory budget. Fewer points are drawn. |

The chart stays usable in every case. After `NoWebGL` or `ContextLost`, the series draws as SVG.

```javascript
onBoostFallback(args) {
  console.warn(args.reason, args.message);
}
```
