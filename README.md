# BundleDeck

**Steam bundle artwork and localization toolkit for game publishers**

[中文版操作手册](GUIDE.zh-CN.md) · [Changelog](CHANGELOG.md) · [Download for Windows](https://github.com/JasenYan/BundleDeck/releases/latest)

Build a library of localized game templates, pair two titles and export side-by-side PNGs and UTF-8 store copy. BundleDeck runs on your computer. It does not require Steam credentials or publish to Steam.

## Start on Windows

1. Download the Windows ZIP from Releases. Extract it to a writable folder. Keep both HTML files beside BundleDeck.exe.
2. Run BundleDeck.exe. The interface starts in Simplified Chinese. Click English in the header to switch. The browser opens at http://127.0.0.1:38742/. Keep the console open. Use the header link to switch between English and Chinese after saving edits.
3. To build from source on 64-bit Windows with .NET Framework 4.x, run build.cmd first. No package manager is required.

## Make your first bundle

1. Choose **Add game**. Give the template a searchable internal name. Use **Add language** to select locales. A new template starts with English in the English interface and Simplified Chinese in the Chinese interface. Add your preferred language before deleting any unwanted default.
2. Enter the localized display title and description, or import UTF-8 TXT files. Text is combined as written. No translation service is used.
3. Drop PNG, JPG/JPEG/JFIF, WebP, GIF, BMP or AVIF files into the matching slots, or import one game's folder. End filenames with a language tag, e.g. `231x174 ENG.png`, `460x430 SCN.png` or `616x706 zh-TW.png`. Browser decoding support is required. Animated images use the first frame on export. Output stays PNG. The actual pixel dimensions must match. A check mark means all four images are present. Text completeness is tracked separately.

| Input per game | Bundle PNG |
| --- | --- |
| 231 × 174 | 462 × 174 |
| 460 × 430 | 920 × 430 |
| 616 × 706 | 1232 × 706 |
| 707 × 464 | 1414 × 464 |

4. To reuse artwork, choose **Image source** in the target language. Linked images follow source changes while copy stays independent. Unlink to restore prior artwork. Remove links before deleting their source. Save the template and repeat for a second game.
5. In **Workspace**, pick left and right games, review the preselected languages and previews. All languages complete on both sides for the chosen mode are selected by default. Uncheck individual languages or select all available languages again. **Swap** reverses artwork and copy. Mixed languages require confirmation. Check linked artwork visually since the confirmation compares selected locales.
6. Choose images, text or both. **Export** writes a new timestamped folder under `exports/`. A full export gives four PNGs, one title and one description per language. Review the output before uploading manually. **Export history** opens previous folders.

## Data and troubleshooting

- Keep the entire `data/` directory private. Each template JSON embeds artwork and text. Back up this folder with the app closed. Copy it beside a fresh installation to migrate. Back up exports separately.
- If a slot rejects an image, check file format and exact width and height. If export is unavailable, check missing fields on both sides or select images only.
- If the browser does not open, check the console and port 38742. Close the console to stop the local service. Avoid editing a template in multiple tabs.
- Share only the original release ZIP. Never distribute a working folder containing publisher assets.

## License

[CC0 1.0 Universal](LICENSE). Commercial use is welcome. Optional credit — BundleDeck by JasenYan. No attribution is required. The dedication covers this project's original code and documentation. Publishers retain their own rights in imported content. No game assets are bundled. Independent project, unaffiliated with Valve.
