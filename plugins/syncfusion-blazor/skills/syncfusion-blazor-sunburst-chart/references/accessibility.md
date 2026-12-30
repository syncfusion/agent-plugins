# Accessibility

The `Blazor Sunburst Chart` component follows accessibility guidelines and standards, including ADA, Section 508, WCAG 2.2, and WAI-ARIA roles.

## Table of Contents
- [Accessibility compliance](#accessibility-compliance)
- [WAI-ARIA attributes](#wai-aria-attributes)
  - [Accessibility-aware properties](#accessibility-aware-properties)
- [Keyboard navigation](#keyboard-navigation)
- [Accessibility-aware behavior](#accessibility-aware-behavior)
- [Ensuring accessibility](#ensuring-accessibility)

## Accessibility compliance

| Accessibility Criteria | Compatibility |
| -- | -- |
| WCAG 2.2 Support | AA |
| Section 508 Support | Full |
| Screen Reader Support | Full |
| Right-To-Left Support | Full |
| Color Contrast | Full |
| Mobile Device Support | Full |
| Keyboard Navigation Support | Full |
| Axe-core Accessibility Validation | Full |

## WAI-ARIA attributes

| Element | Role | Accessible name (`aria-label`) |
|---|---|---|
| Chart root | `region` (default) or `group`, from `AccessibilityRole` | `AccessibilityDescription`; when empty, a description composed from the title, subtitle and hierarchy. |
| Segment | Chart `AccessibilityRole` | `{label}: {value}`; segments below the first level append the root label (`{label}: {value}, {root label}`). |
| Legend item | `SunburstLegendSettings.AccessibilityRole`, otherwise `button` | Legend label; when `SunburstLegendSettings.AccessibilityDescription` is set, `{description} {label}`. |
| Breadcrumb item | `SunburstBreadcrumbSettings.AccessibilityRole`, otherwise `button` | Breadcrumb text; when `SunburstBreadcrumbSettings.AccessibilityDescription` is set, `{description} {text}`. |
| Title | `SunburstTitleSettings.AccessibilityRole`, otherwise `heading` (`aria-level="1"` for `heading`) | `SunburstTitleSettings.AccessibilityDescription`, otherwise the title text. |
| Subtitle | `SunburstSubtitleSettings.AccessibilityRole`, otherwise `heading` (`aria-level="2"` for `heading`) | `SunburstSubtitleSettings.AccessibilityDescription`, otherwise the subtitle text. |

The chart renders its container with `dir="rtl"` when `EnableRTL` is `true`.

### Accessibility-aware properties

| Component | Property | Effect |
|---|---|---|
| `SfSunburstChart` | `AccessibilityDescription` | Text description (`aria-label`) of the chart root. Default `""`. |
| `SfSunburstChart` | `AccessibilityRole` | Role of the chart root. Only `region` and `group` are applied; any other value resolves to `region`. Default `"region"`. |
| `SfSunburstChart` | `Focusable` | Allows the chart to receive focus. Default `true`. |
| `SfSunburstChart` | `FocusBorderColor` | Color of the focus indicator. Default `"red"`. |
| `SfSunburstChart` | `FocusBorderWidth` | Width of the focus indicator. Default `2`. |
| `SfSunburstChart` | `FocusBorderMargin` | Margin between the focused element and its indicator. Default `5`. |
| `SfSunburstChart` | `EnableRTL` | Renders the container with `dir="rtl"`. Default `false`. |
| `SunburstTitleSettings` / `SunburstSubtitleSettings` | `AccessibilityDescription`, `AccessibilityRole`, `Focusable` | Accessible name, role and focusability of the title / subtitle. `Focusable` defaults to `true`; description and role are unset by default (the `heading` role is used). |
| `SunburstLegendSettings` | `AccessibilityDescription`, `AccessibilityRole`, `Focusable` | Accessible name prefix, role and focusability of legend items. `Focusable` defaults to `true`; description and role are unset by default (items use the `button` role). |
| `SunburstBreadcrumbSettings` | `AccessibilityDescription`, `AccessibilityRole`, `Focusable` | Accessible name, role and focusability of breadcrumb items. `AccessibilityRole` defaults to `button`, `Focusable` to `true`. |

```cshtml
<SfSunburstChart TItem="RegionData"
                 Title="Population by Region"
                 Subtitle="Fiscal Year 2026"
                 DataSource="@Regions"
                 IdMemberPath="@nameof(RegionData.Id)"
                 ParentIdMemberPath="@nameof(RegionData.ParentId)"
                 LabelMemberPath="@nameof(RegionData.Label)"
                 ValueMemberPath="@nameof(RegionData.Population)"
                 AccessibilityDescription="Sunburst chart of population by country and state"
                 AccessibilityRole="region"
                 Focusable="true"
                 FocusBorderColor="#0B5FFF"
                 FocusBorderWidth="3"
                 FocusBorderMargin="4"
                 EnableRTL="false"
                 Width="100%" Height="600px">
    <SunburstTitleSettings AccessibilityDescription="Chart title" AccessibilityRole="heading" Focusable="true" />
    <SunburstSubtitleSettings AccessibilityDescription="Chart subtitle" AccessibilityRole="heading" Focusable="true" />
    <SunburstLegendSettings Visible="true"
                            AccessibilityDescription="Toggle a country"
                            AccessibilityRole="button"
                            Focusable="true" />
    <SunburstDrillSettings Enable="true">
        <SunburstBreadcrumbSettings AccessibilityDescription="Navigate to"
                                     AccessibilityRole="button"
                                     Focusable="true" />
    </SunburstDrillSettings>
</SfSunburstChart>
```

## Keyboard navigation

The chart container, segments, title, subtitle, legend items and breadcrumb items are made keyboard-focusable through the `Focusable` parameters listed above, so users can reach them with `Tab` / `Shift` + `Tab`. The focus indicator is drawn with `FocusBorderColor`, `FocusBorderWidth` and `FocusBorderMargin`. Setting `Focusable="false"` on the chart, title, subtitle, legend or breadcrumbs removes the corresponding element from the tab order. Legend items are not focusable while legend toggling is disabled (`ToggleVisibility="false"` or drilled down).

| Key | Target | Action |
|---|---|---|
| `Tab` / `Shift` + `Tab` | Chart, segments, legend, breadcrumbs | Moves focus into and out of the chart elements. |
| `Alt` + `J` | Page | Moves focus to the focusable chart. |
| `Left` / `Right` | Segment | Moves to the previous / next segment at the same level (wraps around). |
| `Down` / `Up` | Segment | Moves to the overlapping segment at the next outer / inner level (wraps around). |
| `Left` / `Right` / `Up` / `Down` | Legend item | Moves to the previous / next legend item. |
| `Left` / `Right` | Breadcrumb item | Moves to the previous / next breadcrumb item. |
| `Enter` | Segment | Same as a double-click: drills down when drill is enabled. |
| `Space` | Segment | Same as a click: selects the segment. |
| `Enter` / `Space` | Legend or breadcrumb item | Toggles the legend item or navigates to the breadcrumb level. |

## Accessibility-aware behavior

- **Accessible segment names** — Every segment exposes an accessible name combining its label, value and root label.
- **Drill activation** — Drill-down and drill-up are triggered by double-click or the `Enter` key on a focused segment, and by a breadcrumb click or `Enter` / `Space` on a focused breadcrumb item. See [Drill-Down](drill-down.md).
- **Right-to-left** — Set `EnableRTL="true"` to render the chart container with `dir="rtl"`.

## Ensuring accessibility

Verify the chart with automated checks (for example axe-core) combined with manual keyboard and screen reader testing. Supply `AccessibilityDescription` on the chart, title, subtitle, legend and breadcrumbs when the default names are not meaningful for your data.
