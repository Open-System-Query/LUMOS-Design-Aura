# LUMOS-Design-Aura

Prismatic-backdrop, smoked-glass widget, and wave-dock **Aura** design pack for [LUMOS](https://github.com/Open-System-Query/lumos) and [LUMUI](https://github.com/open-system-query/lumui), spanning smartphone and widescreen desktop modes.

[![License: GPL-3.0-only](https://img.shields.io/badge/License-GPL--3.0--only-blue.svg)](LICENSE)

<p>
  <img src="docs/media/aura-hero.png" alt="Aura design pack across Home, App Drawer, and Power Control Shade" width="100%" />
</p>

---

## Highlights

- **Sparse 4×5 Multi-Page Home with Direct Drag-and-Drop:** Long-press any app shortcut or live widget to place it on any cell, swap items 1-for-1, resize widgets (`2×1` or `4×1`), drag across screen edges to move between pages, drop shortcuts onto the left or right dock slots, or drop onto **Remove from Home**.
- **Separate Translucent Curved Wave Dock:** Floats independently above the stationary wallpaper with customizable left and right shortcuts around the centered 4×4 App Drawer button.
- **Vertical App Drawer & Power Control Shade:** Bottom-to-top App Drawer transitions, top Power Control Bar shade, and swipe-up lock screen.
- **Unified LUMUI Live Widgets:** Long-press empty space to add smoked-glass live widgets for any live-data app (Weather, Calendar, Media, Music, Clock, Battery, Compass, Radio, Tasks, Notes, and more), pulled from the exact same `LumuiLiveDataHub` source as Mosaic Live Tiles.
- **Widescreen Desktop Workspace:** Matching desktop layout with a compact curved valley around the centered App Drawer and outer-grouped dock shortcuts.

<p>
  <img src="docs/media/aura-desktop.png" alt="Aura desktop workspace" width="100%" />
</p>

---

## Using or Extending Aura

- **Switch live:** Open **Settings → Theme → Presentation** in LUMOS and choose **Aura**, then adjust indicator colors, dock shortcuts, widget visibility, and wallpaper in **Settings → Theme → Personalization**.
- **Create a custom variant:** Copy [Packs/aura.presentation.json](Packs/aura.presentation.json), customize slots or colors, and drop it into `/data/lumos/presentations/` on your device or import it into [LUMOS-Companion](https://github.com/Open-System-Query/lumos-companion).

## Building

```sh
dotnet build LUMOS-Design-Aura.slnx -c Release
```

## Related Repositories

- **[LUMOS](https://github.com/Open-System-Query/lumos):** Core mobile operating system.
- **[LUMUI](https://github.com/open-system-query/lumui):** General-purpose semantic UI framework.
- **[LUMOS-Design-Mosaic](https://github.com/Open-System-Query/lumos-design-mosaic):** Mosaic presentation pack.
- **[LUMOS-Companion](https://github.com/Open-System-Query/lumos-companion):** Cross-platform desktop companion window.

## License

GPL-3.0-only. See [LICENSE](LICENSE).
