# API Reference

Public surface of `SfSunburstChart<TItem>` (namespace `Syncfusion.Blazor.Charts`, package `Syncfusion.Blazor.Charts`). Child components are placed inside `<SfSunburstChart>`.

## SfSunburstChart parameters

| Parameter | Type | Default | Topic |
|---|---|---|---|
| `DataSource` | `IEnumerable<TItem>?` | null | [working-with-data](working-with-data.md) |
| `IdMemberPath`, `ParentIdMemberPath`, `LabelMemberPath`, `ValueMemberPath` | `string` | `""` | [working-with-data](working-with-data.md) |
| `Width`, `Height` | `string` | `"100%"` | [dimensions](dimensions.md) |
| `ID` | `string` | auto | DOM id of the chart |
| `Background` | `string` | theme | [appearance](appearance.md) |
| `Theme` | `Theme` | `Material` | [appearance](appearance.md) |
| `Palette` | `string[]` | theme | [appearance](appearance.md) |
| `Radius` / `InnerRadius` | `double` | `1` / `0.2` | [appearance](appearance.md) |
| `StartAngle` / `EndAngle` | `double` | `0` / `360` | [appearance](appearance.md) |
| `Title`, `Subtitle` | `string` | `""` | [appearance](appearance.md) |
| `EnableRTL` | `bool` | `false` (renders `dir="rtl"` when true) | [accessibility](accessibility.md) |
| `EnableAnimation` | `bool` | `true` | [animation](animation.md) |
| `AnimationType` | `SunburstAnimationType` | `Rotation` | [animation](animation.md) |
| `AccessibilityDescription` | `string` | `""` | [accessibility](accessibility.md) |
| `AccessibilityRole` | `string` | `"region"` | [accessibility](accessibility.md) |
| `Focusable` | `bool` | `true` | [accessibility](accessibility.md) |
| `FocusBorderColor` / `FocusBorderWidth` / `FocusBorderMargin` | `string` / `double` / `double` | `"red"` / `2` / `5` | [accessibility](accessibility.md) |

## Events

| Event | Type | Args |
|---|---|---|
| `Loaded` | `EventCallback` | `SunburstLoadedEventArgs` |
| `PointClick` | `EventCallback` | `SunburstPointClickEventArgs<TItem>` |
| `SelectionChanged` | `EventCallback` | `SunburstSelectionChangedEventArgs<TItem>` |
| `LegendClick` | `EventCallback` | `SunburstLegendClickEventArgs<TItem>` |
| `DrillDownStarting`, `DrillUpStarting` | `EventCallback` | `SunburstDrillStartingEventArgs<TItem>` (`Cancel`) |
| `DrillDownCompleted`, `DrillUpCompleted` | `EventCallback` | `SunburstDrillEventArgs<TItem>` |
| `LegendItemRendering` | `Action` | `SunburstLegendItemRenderingEventArgs<TItem>` |
| `TooltipRendering` | `Action` | `SunburstTooltipRenderingEventArgs<TItem>` |
| `DataLabelRendering` | `Action` | `SunburstDataLabelRenderingEventArgs<TItem>` |
| `SegmentRendering` | `Action` | `SunburstSegmentRenderingEventArgs<TItem>` |
| `Exporting` | `Action` | `ChartExportEventArgs` |
| `ExportCompleted` | `Action` | `ExportEventArgs` |
| `PrintCompleted` | `Action` | — |

Details: [events](events.md). Supporting types: `SunburstPointInfo` (`Label`, `Value`), `SunburstFontModel`, `SunburstDrillPointInfo<TItem>`.

## Methods

| Method | Topic |
|---|---|
| `PrintAsync()` | [print-export](print-export.md) |
| `ExportAsync(ExportType type, string fileName, PdfPageOrientation? orientation = null, bool allowDownload = true, bool isBase64 = false)` → `Task<string?>` | [print-export](print-export.md) |

## Child components

| Component | Parameters | Topic |
|---|---|---|
| `SunburstChartBorder` | `Color` (`transparent`), `Width` (`0`) | [appearance](appearance.md) |
| `SunburstChartMargin` | `Left`/`Right`/`Top`/`Bottom` (`10`) | [appearance](appearance.md) |
| `SunburstTitleSettings` | `Position` (`SunburstTitlePosition?`), `FontFamily`, `FontStyle`, `FontWeight`, `Size`, `Color`, `AccessibilityDescription`, `AccessibilityRole`, `Focusable` (`true`) | [appearance](appearance.md) |
| `SunburstSubtitleSettings` | same as title settings | [appearance](appearance.md) |
| `SunburstDataLabelSettings` | `Visible` (`false`), `OverflowMode` (`Trim`), `RotationMode` (`Normal`); child `SunburstDataLabelTextStyle` (`FontSize`, `FontWeight`, `FontFamily`, `FontStyle`, `Opacity` `1`, `Color`) | [data-label](data-label.md) |
| `SunburstLegendSettings` | `Visible` (`false`), `Position` (`Bottom`), `Background` (`transparent`), `Opacity` (`1`), `ItemPadding` (`8`), `ToggleVisibility` (`true`), `ShapeWidth`/`ShapeHeight` (`10`), `AccessibilityDescription`, `AccessibilityRole`, `Focusable` (`true`); children `SunburstLegendTextStyle`, `SunburstLegendBorder` (`Width` `0`, `Color` `transparent`) | [legend](legend.md) |
| `SunburstHighlightSettings` | `Enable` (`false`), `Mode` (`All`), `Color`, `Opacity` (`1`) | [highlight](highlight.md) |
| `SunburstSelectionSettings` | `Enable` (`false`), `Mode` (`Single`), `Color`, `Opacity` (`1`) | [selection](selection.md) |
| `SunburstDrillSettings` | `Enable` (`false`), `ShowBreadcrumbs` (`true`), `BreadcrumbHorizontalAlignment` (`Left`), `BreadcrumbVerticalAlignment` (`Top`); child `SunburstBreadcrumbSettings` (`AccessibilityDescription`, `AccessibilityRole` `button`, `Focusable` `true`, `Size`, `FontFamily`, `FontWeight`, `FontStyle`, `Format`, `Separator` `/`, `Color`, `SeparatorColor`, `SeparatorPadding` `5px`) | [drill-down](drill-down.md) |
| `SunburstTooltipSettings` | `Enable` (`false`), `Format`, `EnableHighlight` (`false`), `Opacity` (`1`), `HeaderText`, `Fill`, `ShowHeaderLine` (`true`); children `SunburstTooltipTextStyle` (`FontSize`, `FontFamily`, `FontWeight`, `Color`, `FontStyle`, `Opacity` `1`), `SunburstTooltipBorder` (`Color`, `Width`) | [tooltip](tooltip.md) |

## Enums

| Enum | Values |
|---|---|
| `SunburstLabelOverflowMode` | `Trim`, `Hide`, `None` |
| `SunburstLabelRotationMode` | `Angle`, `Normal` |
| `SunburstLegendPosition` | `Top`, `Bottom`, `Left`, `Right` |
| `SunburstTitlePosition` | `Top`, `Bottom`, `Left`, `Right` |
| `SunburstAnimationType` | `Rotation`, `FadeIn` |
| `SunburstSelectionMode` | `Child`, `All`, `Parent`, `Single` |
| `SunburstHighlightMode` | `Child`, `All`, `Parent`, `Single` |
| `BreadcrumbHorizontalAlignment` | `Left`, `Center`, `Right` |
| `BreadcrumbVerticalAlignment` | `Top`, `Bottom` |

## Unsupported

Templates and data adaptors are not supported.
