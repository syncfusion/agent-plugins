# `series.setData` and `series.addPoint` for Live Stock Charts

## Table of Contents
- [Why these two APIs](#why-these-two-apis)
- [Resolving the Series](#resolving-the-series)
- [`series.setData` — Update the Current Candle](#seriessetdata--update-the-current-candle)
- [`series.addPoint` — Append a New Candle](#seriesaddpoint--append-a-new-candle)
- [The Tick Loop](#the-tick-loop)
- [Pairing with the Reactive Array](#pairing-with-the-reactive-array)
- [Starting and Stopping the Loop](#starting-and-stopping-the-loop)
- [WebSocket / Polling Variants](#websocket--polling-variants)
- [Common Mistakes](#common-mistakes)

## Why these two APIs

A live stock chart receives a continuous stream of price ticks. Each tick is one of two kinds:

| Tick Kind | Meaning | Series API |
|-----------|---------|------------|
| **Same bar** | The tick's timestamp still falls inside the current candle (e.g. same minute) | `series.setData(candle, 0)` |
| **New bar** | The tick's timestamp has crossed into the next interval (e.g. next minute) | `series.addPoint(candle, 100)` |

By calling one of these two methods, you tell Syncfusion to mutate the underlying data store **in place** — no full re-render, no `refresh()` round-trip. The chart stays smooth even with frequent updates.

```text
        ┌──────────────────────────┐
incoming│   new tick (price + ts)  │
tick ──▶│                          │
        └──────────┬───────────────┘
                   │
                   ▼
       ┌────────────────────────────┐
       │ same timestamp as last?    │
       └──────────┬─────────────────┘
            yes   │   no
        ┌─────────┴─────────┐
        ▼                   ▼
series.setData        series.addPoint
(point, 0)            (point, 100)
```

## Resolving the Series

The `setData` and `addPoint` methods live on the underlying **Series** object, not on the StockChart itself. In Vue 3 you reach the series through a template ref.

**Template ref requirement**

```vue
<ejs-stockchart ref="stockChart" id="liveCandlestickChart" ...>
```

The ref must match the key used in `this.$refs.<name>`.

**Helper that handles both wrapper versions**

```javascript
methods: {
  getCandleSeries() {
    const ref = this.$refs && this.$refs.stockChart;
    if (!ref) return null;

    // Most builds: ej2Instances is the StockChart instance.
    const chart = ref.ej2Instances ?? ref;

    // StockChart series first, then inner Chart series fallback.
    if (chart.series && chart.series.length) {
      return chart.series[0];
    }
    if (chart.chart && chart.chart.series && chart.chart.series.length) {
      return chart.chart.series[0];
    }
    return null;
  }
}
```

If the ref is not yet bound or the series has not been initialized yet, `getCandleSeries()` returns `null` and the tick loop no-ops safely.

## `series.setData` — Update the Current Candle

When the new tick belongs to the current candle, you replace the **last point** of the series with an updated candle. Use `duration = 0` so the change is invisible — the candle body just adjusts as if a real exchange pushed a new trade.

```javascript
methods: {
  updateCurrentPoint(candle) {
    const series = this.getCandleSeries();
    if (!series) return;
    if (typeof series.setData === "function") {
      series.setData(candle, 0); // 0 = no animation
    }
  }
}
```

**Constructing the updated candle**

```javascript
const PRICE_MOVEMENT_MULTIPLIER = 2;

function createUpdatedCandle(currentCandle) {
  const movement = (Math.random() - 0.5) * PRICE_MOVEMENT_MULTIPLIER;
  const newClose = Math.max(1, currentCandle.close + movement);

  return {
    x: currentCandle.x,                       // <-- same timestamp
    open: currentCandle.open,                 // <-- open is preserved
    high: Math.max(currentCandle.high, newClose),
    low: Math.min(currentCandle.low, newClose),
    close: newClose,
    volume: currentCandle.volume + randomBetween(0.01, 0.3)
  };
}
```

**Important rules**
- `open` is preserved — you do not "re-open" a candle mid-minute.
- `high` only grows (`Math.max`), `low` only shrinks (`Math.min`) — never look back in time.
- `close` is the only field that may move in either direction.

## `series.addPoint` — Append a New Candle

When the tick's timestamp has crossed into the next minute, you append a brand new candle. The new candle's `open` equals the previous candle's `close` so there is no gap on the chart.

```javascript
methods: {
  addNewPoint(candle) {
    const series = this.getCandleSeries();
    if (!series) return;
    if (typeof series.addPoint === "function") {
      series.addPoint(candle, 100); // 100ms draw-in animation
    }
  }
}
```

**Constructing the next candle**

```javascript
const ONE_MINUTE_MS = 60 * 1000;

function createNewCandle(previousCandle) {
  const openingPrice = previousCandle.close;

  return {
    x: new Date(previousCandle.x.getTime() + ONE_MINUTE_MS),
    open: openingPrice,
    high: openingPrice,
    low: openingPrice,
    close: openingPrice,                  // placeholder
    volume: randomBetween(0.1, 1)         // placeholder
  };
}
```

The placeholder `high`, `low`, `close`, `volume` values are immediately overwritten on the next same-timestamp tick, so it is fine to start with the open price.

## The Tick Loop

A single `setInterval` drives both code paths. Use a counter that "rolls over" every `UPDATES_PER_CANDLE` ticks to decide between same-bar updates and new-bar appends.

```javascript
const UPDATE_INTERVAL_MS = 100;
const UPDATES_PER_CANDLE = 10;

export default {
  data() {
    return {
      updateIndex: 0,
      updateTimer: null,
      isPageClosing: false
    };
  },
  methods: {
    processDynamicUpdate() {
      if (this.isPageClosing || !this.seriesData.length) return;
      if (!document.getElementById("liveCandlestickChart")) {
        this.stopDynamicUpdates();
        return;
      }

      const lastIndex = this.seriesData.length - 1;
      const currentCandle = this.seriesData[lastIndex];
      const shouldAddNewCandle =
        this.updateIndex > 0 && this.updateIndex % UPDATES_PER_CANDLE === 0;

      if (shouldAddNewCandle) {
        const newCandle = createNewCandle(currentCandle);
        this.seriesData.push(newCandle);   // <-- reactive push
        this.addNewPoint(newCandle);       // <-- series.addPoint
      } else {
        const updatedCandle = createUpdatedCandle(currentCandle);
        this.seriesData[lastIndex] = updatedCandle; // <-- reactive update
        this.updateCurrentPoint(updatedCandle);     // <-- series.setData
      }

      this.updateIndex++;
    },

    startDynamicUpdates() {
      if (this.updateTimer !== null) return;
      this.updateTimer = window.setInterval(
        this.processDynamicUpdate,
        UPDATE_INTERVAL_MS
      );
    },

    stopDynamicUpdates() {
      if (this.updateTimer !== null) {
        window.clearInterval(this.updateTimer);
        this.updateTimer = null;
      }
    }
  }
};
```

## Pairing with the Reactive Array

Always pair the series-API call with a reactive array mutation. Syncfusion's `setData` / `addPoint` updates the internal data store, but your Vue component reads from the reactive `seriesData` ref. If you forget to mutate the array, components that read `seriesData` (like an OHLCV info panel) will drift out of sync.

| Scenario | Series call | Reactive mutation |
|----------|-------------|-------------------|
| Same bar | `series.setData(candle, 0)` | `this.seriesData[lastIndex] = candle` |
| New bar | `series.addPoint(candle, 100)` | `this.seriesData.push(candle)` |

In Vue 3, both assignments are tracked by the reactivity system as long as `seriesData` is declared in `data()` (or returned from `setup()`). For Options API, you can mutate the array index directly without `this.$set`.

## Starting and Stopping the Loop

The tick loop must start **only after the chart is fully rendered**, otherwise the series instance may not exist yet.

```javascript
mounted() {
  window.addEventListener("beforeunload", this.handleBeforeUnload);
},
beforeUnmount() {
  this.handleBeforeUnload();
  window.removeEventListener("beforeunload", this.handleBeforeUnload);
},
methods: {
  loaded() {
    if (this.isPageClosing) return;
    if (!document.getElementById("liveCandlestickChart")) return;
    this.startDynamicUpdates(); // start the loop only here
  },

  handleBeforeUnload() {
    this.isPageClosing = true;
    this.stopDynamicUpdates();
  }
}
```

**Template wiring**

```vue
<ejs-stockchart
  ref="stockChart"
  id="liveCandlestickChart"
  :load="load"
  :loaded="loaded"
  ...
>
```

The `loaded` event fires after the chart's first paint. `load` (which runs earlier) is a good place to apply theme overrides.

## WebSocket / Polling Variants

The same `setData` / `addPoint` pattern works for any tick source. Replace the local generator with a network-driven one and the rest of the loop is identical.

**WebSocket variant**

```javascript
connectWebSocket() {
  this.ws = new WebSocket("wss://api.example.com/stock-prices");

  this.ws.onmessage = (event) => {
    const tick = JSON.parse(event.data); // { timestamp, price, volume }
    this.handleIncomingTick(tick);
  };
},

handleIncomingTick(tick) {
  const lastIndex = this.seriesData.length - 1;
  const current = this.seriesData[lastIndex];
  const sameMinute =
    Math.floor(new Date(tick.timestamp).getTime() / 60000) ===
    Math.floor(current.x.getTime() / 60000);

  if (sameMinute) {
    const updated = {
      ...current,
      high: Math.max(current.high, tick.price),
      low: Math.min(current.low, tick.price),
      close: tick.price,
      volume: current.volume + (tick.volume ?? 0)
    };
    this.seriesData[lastIndex] = updated;
    this.updateCurrentPoint(updated); // <-- series.setData
  } else {
    const next = {
      x: new Date(tick.timestamp),
      open: tick.price,
      high: tick.price,
      low: tick.price,
      close: tick.price,
      volume: tick.volume ?? 0
    };
    this.seriesData.push(next);
    this.addNewPoint(next); // <-- series.addPoint
  }
}
```

**Polling variant**

```javascript
startPolling(intervalMs = 3000) {
  this.stopPolling();
  this.pollInterval = window.setInterval(async () => {
    const res = await fetch("/api/latest-price");
    const tick = await res.json();
    this.handleIncomingTick(tick);
  }, intervalMs);
}
```

The polling / WebSocket variant differs from the timer-driven one only in **what triggers a tick**; the `setData` / `addPoint` decision logic is the same.

## Common Mistakes

- **Calling `setData` / `addPoint` before `loaded` fires.** The series instance may not exist yet, so the helper returns `null` and the call silently no-ops. Always start the loop in the `loaded` handler.
- **Mutating the array without calling the series API (or vice versa).** If you only call `series.setData` but don't update `seriesData`, your Vue reactive state drifts out of sync and any consumer (info panel, watch, computed) will read stale values.
- **Calling the series API without mutating the array.** If you push into `seriesData` but forget `series.addPoint`, the chart will not redraw.
- **Forgetting `duration` and getting jarring animations.** Pass `0` for same-bar updates (`setData`) and a small value like `100` for new candles (`addPoint`). The defaults can produce a visible "flash" on rapid updates.
- **Not stopping the interval.** Always clear the `setInterval` in `beforeUnmount` and on `beforeunload`, otherwise the timer keeps firing after the component is destroyed and tries to mutate a dead chart.
- **Reaching into `chart.chart.series` directly.** The wrapper version determines whether the series is at `chart.series[0]` or `chart.chart.series[0]`. Use the `getCandleSeries()` helper with the documented fallback order instead of hard-coding one path.
- **Empty initial data.** If `seriesData` is `[]` on first render, the axes, range selector, and `LastValueLabel` will not position correctly. Always seed the array synchronously in `data()`.