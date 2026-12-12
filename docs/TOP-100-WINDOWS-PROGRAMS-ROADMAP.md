# Top 100 free Windows programs

**Status:** planning only. This file does not add site routes, downloads, or binaries.

**Batch 1 to build next:** [Atlas Media Studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio) — Video, Audio & Image Toolkit, tools 1–10, v1.0.

**Last license check:** 12 December 2026, against the GitHub repository named in each row. Pin a commit or package version in the suite repo and read that copy of `LICENSE` before you add the dependency. A license that was true on this date can change on `main`.

خطة فقط، بلا صفحات جديدة وبلا ملفات تنفيذية. مئة أداة ويندوز عامة في ثمانية برامج مجمّعة، ولكل أداة صفحة هبوط لاحقًا على الموقع. الدفعة التي تُبنى الآن هي استوديو أطلس للوسائط: عشر أدوات في الإصدار 1.0، في المستودع الموجود `abdelaziz-maysara-hm/atlas-media-studio`. ورق PDF وNetSec Atlas Tools يبقيان برنامجين قائمين ولا يُعاد بناؤهما هنا.

---

## 1. Executive summary

Ship **eight Windows applications**, not one hundred repositories. Each application is one C# suite: one installable `.exe`, one sidebar, many tools. Each tool still gets its own indexable page on `netsecatlas.com`, because that is what people search for (a converter, a disk-usage view, a screenshot tool), while the download is the suite.

Two programs already shipped stay **outside** the eight suites. Do not fold them in and do not rebuild them:

| Flagship | What it already is | Repo | Live pages |
| --- | --- | --- | --- |
| **Waraq PDF** | Offline PDF viewer, editor, and toolbox (merge, split, compress, PDF to Word, page images, OCR, annotations). Own code is MIT. The official build bundles PyMuPDF (AGPL-3.0). | [abdelaziz-maysara-hm/waraq-pdf](https://github.com/abdelaziz-maysara-hm/waraq-pdf) | `/ar/tools/waraq-pdf` and `/en/tools/waraq-pdf` |
| **NetSec Atlas Tools** | Network and security utilities. Public download is 2.4.0 (35 tools). Source in this repo under `desktop/` is WPF on **.NET 10 LTS**, MIT. | This repo, `desktop/` | `/ar/tools/netsec-atlas-tools`, `/en/tools/netsec-atlas-tools`, and `/tools/<id>` for each tool |

[Atlas BG Remover](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover) is also already published (`/tools/atlas-bg-remover`). It is catalog item 49. Leave that Python app where it is. The Images suite links to it. Do not port it.

The eight suites:

| Batch | Suite | Arabic name | Proposed repo | Tools | v1.0 scope |
| --- | --- | --- | --- | --- | --- |
| 1 | **Atlas Media Studio** | استوديو أطلس للوسائط | [atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio) (exists, README only) | 1–10 | **These 10. This is the batch to build.** |
| 2 | Atlas Capture Studio | استوديو أطلس للالتقاط | `abdelaziz-maysara-hm/atlas-capture-studio` (not created yet) | 11–22 | Do not start until Batch 1 has a Windows-tested x64 exe |
| 3 | Atlas Files | أطلس للملفات | `atlas-files` | 23–36 | Same gate |
| 4 | Atlas Documents | أطلس للمستندات | `atlas-documents` | 37–48 | Same gate |
| 5 | Atlas Images | أطلس للصور | `atlas-images` | 49–60 | Same gate. Item 49 stays in `atlas-bg-remover` |
| 6 | Atlas System | أطلس للنظام | `atlas-system` | 61–74 | Same gate |
| 7 | Atlas Productivity | أطلس للإنتاجية | `atlas-productivity` | 75–88 | Same gate |
| 8 | Atlas Disk | أطلس للأقراص | `atlas-disk` | 89–100 | Same gate. The USB writer does not ship in that suite's first tag |

Create a suite repo when that batch starts. Do not open seven empty repositories now.

Commercial names in the catalog (Format Factory, HandBrake, WinRAR, TreeSize, Everything, Snagit, CCleaner, and the rest) are the products people already look for. Use them as the search language of the landing page. Do not imply that our tool is those products, includes every feature, or is affiliated with them. This catalog is **not** a search-volume measurement. Do not invent impression counts, keyword-tool figures, or traffic promises. The same rule is already in [desktop/docs/TOOL-CATALOG-2.5.md](../desktop/docs/TOOL-CATALOG-2.5.md).

---

## 2. How the pieces fit together

```
netsecatlas.com/ar/tools/<slug>     one indexable page per tool (Arabic)
netsecatlas.com/en/tools/<slug>     the same slug (English), ADR-013
        |
        +-- download button --> https://netsecatlas.com/downloads/<Suite>.exe
                                    one exe for the whole suite
                                    SHA-256 beside it
        |
        +-- the exe opens on that tool (command line: --tool <slug>)
```

Slug rules, matching pages that already exist (`waraq-pdf`, `atlas-bg-remover`, `atlas-capture`, `spf-record-analyzer`):

- Lowercase kebab-case.
- The same slug in `/ar/tools/` and `/en/tools/`.
- A tool that already has a live page **keeps that slug**. Items 11, 12, 14, 15, and 49 reuse `atlas-capture`, `atlas-screen-recorder`, `atlas-clip`, `atlas-sound-recorder`, and `atlas-bg-remover`.
- Do not reuse an id from `desktop/` (`hashchecker`, `startup`, `wifiqr`, `encoding`, `subnet`, …) or from [desktop/docs/TOOL-CATALOG-2.5.md](../desktop/docs/TOOL-CATALOG-2.5.md). Where the job overlaps, the row says so.
- Do not add these routes in this repository until the suite exe exists and has passed the Windows gate. The sitemap is generated from real routes. A page with no file to download is an empty promise.

When a suite ships, add pages in a **separate** change to this repo, the same way Waraq and Atlas BG Remover were added (`artifacts/techpulse-ar/src/content/standalone-programs.json` for a program, and per-tool copy in the same style as `desktop-tool-pages.json`). Arabic and English copy are written independently. Do not hand-edit `sitemap.xml`.

Suite home pages (`/tools/atlas-media-studio` and the other seven) are not part of the 100. Add a home page with the first published exe, and link each tool page to it.

---

## 3. Catalog

Engine column is the library or API that should power the tool. "Equivalent" is the product people search for. GPL and freeware products in that column are **names only**. Do not copy their source into an MIT suite and do not link them. The integration rule for each engine is in [section 4](#4-engines-and-licenses).

### Batch 1 — Atlas Media Studio (v1.0, build this)

Repo: [abdelaziz-maysara-hm/atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio). The repository exists and contains a README only. Video and audio go through an LGPL build of FFmpeg, run as `ffmpeg.exe` / `ffprobe.exe` next to the app. Images in this batch go through ImageSharp **2.1.11** (Apache-2.0). The user works on files they already have. There is no downloader.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 1 | Video Converter | محوّل الفيديو | Format Factory, HandBrake, Any Video Converter | FFmpeg, LGPL-2.1-or-later, [FFmpeg/FFmpeg](https://github.com/FFmpeg/FFmpeg) | `media-video-converter` |
| 2 | Video Compressor | ضغط الفيديو | HandBrake, VideoProc Converter, Format Factory | FFmpeg, same build as tool 1 | `media-video-compressor` |
| 3 | Video Trimmer | قص الفيديو | LosslessCut, Format Factory | FFmpeg. Prefer stream copy when the cut lands on a keyframe; re-encode when it does not, and say which one happened | `media-video-trimmer` |
| 4 | Video Merger | دمج الفيديو | Shotcut, Format Factory | FFmpeg concat. Refuse to silently stretch clips that do not share a resolution and frame rate; show the mismatch | `media-video-merger` |
| 5 | Extract Audio from Video | استخراج الصوت من الفيديو | Format Factory, VLC | FFmpeg | `media-extract-audio` |
| 6 | Audio Converter | محوّل الصوت | Format Factory, Freemake Audio Converter, Audacity | FFmpeg. Optional tag copy: [Zeugma440/atldotnet](https://github.com/Zeugma440/atldotnet) (MIT), not TagLib# (LGPL-2.1) | `media-audio-converter` |
| 7 | Audio Trimmer | قص الصوت | Audacity, mp3DirectCut | FFmpeg. [naudio/NAudio](https://github.com/naudio/NAudio) (MIT) for waveform preview and playback | `media-audio-trimmer` |
| 8 | Image Converter | محوّل الصور | IrfanView, XnConvert, Format Factory | [SixLabors/ImageSharp](https://github.com/SixLabors/ImageSharp) **v2.1.11** (Apache-2.0). HEIC is tool 52, not this one | `media-image-converter` |
| 9 | Image Resizer | تغيير أبعاد الصور | FastStone Photo Resizer, IrfanView | ImageSharp 2.1.11 | `media-image-resizer` |
| 10 | Image Compressor | ضغط الصور | Caesium, FileOptimizer, TinyPNG | ImageSharp 2.1.11. Quality is a number the user sets. Do not upload the image to a compression website | `media-image-compressor` |

v1.0 is done when these ten tools open from one exe, in Arabic and English, and each one has been driven on Windows x64 against a sample file. Tools 11 onward are not a surprise addition to the 1.0 tag.

### Batch 2 — Atlas Capture Studio

Do not add features to [atlas-recorders](https://github.com/abdelaziz-maysara-hm/atlas-recorders). That repo is the current home of the four live zips. New capture work goes in `atlas-capture-studio` when this batch starts. Until the new exe is published, the four existing slugs stay on the zips they have today.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 11 | Screenshot | لقطة الشاشة | Snagit, ShareX, Greenshot, Lightshot | Windows.Graphics.Capture via [microsoft/CsWinRT](https://github.com/microsoft/CsWinRT) (MIT). Encode with ImageSharp 2.1.11. Page already live | `atlas-capture` |
| 12 | Screen recorder | تسجيل الشاشة | OBS Studio, Bandicam, Camtasia | Windows.Graphics.Capture + NAudio (MIT) + the LGPL FFmpeg build for the file. Do not link OBS (GPL-2.0) | `atlas-screen-recorder` |
| 13 | GIF recorder | تسجيل GIF | ScreenToGif, LICEcap | Same capture path. GIF encode with ImageSharp 2.1.11. ScreenToGif is MS-PL and is an app, not a library to embed | `capture-gif-recorder` |
| 14 | Clipboard history | سجل الحافظة | Ditto, ClipClip, the Windows clipboard history | Clipboard via [microsoft/CsWin32](https://github.com/microsoft/CsWin32) (MIT) and `dotnet/runtime` (MIT). Text-only helper [CopyText/TextCopy](https://github.com/CopyText/TextCopy) (MIT). Ditto is GPL-3.0: name only. Store history locally, no account | `atlas-clip` |
| 15 | Sound recorder | تسجيل الصوت | Audacity, Windows Voice Recorder | NAudio (MIT). Audacity is GPL-3.0: name only | `atlas-sound-recorder` |
| 16 | OCR | التعرّف على النص في الصورة | ABBYY FineReader, PowerToys Text Extractor | [tesseract-ocr/tesseract](https://github.com/tesseract-ocr/tesseract) (Apache-2.0) through [charlesw/tesseract](https://github.com/charlesw/tesseract) (Apache-2.0). Also Windows.Media.Ocr when the Arabic or English language pack is installed (OS component, no extra repo). Waraq already uses both for PDF pages; this tool is for images and screen regions | `capture-ocr` |
| 17 | Color picker | قطّارة الألوان | Instant Eyedropper, ColorPic, ShareX color picker | A screen pixel via CsWin32. Convert with [tompazourek/Colourful](https://github.com/tompazourek/Colourful) (MIT) | `capture-color-picker` |
| 18 | Scrolling capture | لقطة صفحة طويلة | Snagit scrolling capture, ShareX | Capture plus stitch with ImageSharp 2.1.11. Ship only after a Windows test on a real long window, not a mocked bitmap | `capture-scrolling` |
| 19 | Annotate a screenshot | التعليق على اللقطة | Snagit editor, ShareX | [mono/SkiaSharp](https://github.com/mono/SkiaSharp) (MIT) over Skia ([google/skia](https://github.com/google/skia), BSD-3-Clause). Do not use SixLabors.ImageSharp.Drawing (Six Labors Split License on the 2.1 and 3.x tags) | `capture-annotate` |
| 20 | Video to GIF | تحويل فيديو إلى GIF | ezgif, ScreenToGif | LGPL FFmpeg for frames, ImageSharp 2.1.11 for the GIF. Local file only | `capture-video-to-gif` |
| 21 | Always on top | تثبيت النافذة في المقدمة | PowerToys always on top, DeskPins | `SetWindowPos` via CsWin32. PowerToys itself is MIT ([microsoft/PowerToys](https://github.com/microsoft/PowerToys)) but it is an app: write this feature, do not vendor PowerToys | `capture-always-on-top` |
| 22 | Redact a screenshot | إخفاء أجزاء من اللقطة | Snagit blur, ShareX | SkiaSharp. The saved file must not keep the original pixels under the box. Say so in the UI. A rectangle drawn over a copy is not enough if the original file is left beside it | `capture-redact` |

### Batch 3 — Atlas Files

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 23 | Archive manager | إدارة الأرشيف | 7-Zip, WinRAR, WinZip | [adamhathcock/sharpcompress](https://github.com/adamhathcock/sharpcompress) (MIT): create and extract zip, 7z, tar, gzip, bzip2. RAR is extract-only. Read the headers under `Compressors/Rar` before enabling it; that code is an unRAR port, and the unRAR restriction forbids creating RAR archives. Do not link [ip7z/7zip](https://github.com/ip7z/7zip) (LGPL plus the unRAR restriction) | `files-archive` |
| 24 | Disk usage | ما الذي يملأ القرص | TreeSize, WizTree, WinDirStat | `dotnet/runtime` directory walk. WinDirStat is GPL-3.0: name only. Overlaps the unpublished 2.5 tool `largest-files-report`; leave that tool in `desktop/`, this is the consumer program | `files-disk-usage` |
| 25 | File name search | البحث عن ملف بالاسم | Everything, Listary | NTFS USN enumeration, `FSCTL_ENUM_USN_DATA`, via CsWin32. Everything (voidtools) is freeware and does not publish the source; do not invent a repository URL. Fall back to a normal directory walk on exFAT and network drives, and say that the instant index is NTFS-only | `files-name-search` |
| 26 | Search inside files | البحث داخل الملفات | Agent Ransack, dnGrep | `dotnet/runtime` file read and `Regex`. dnGrep is GPL-3.0: name only. Skip binaries. Cap the file size | `files-content-search` |
| 27 | Batch rename | إعادة تسمية دفعة واحدة | Bulk Rename Utility, Advanced Renamer, PowerToys PowerRename | `dotnet/runtime`. Preview every new name and refuse collisions before the first rename. PowerRename is a behavior reference inside PowerToys (MIT), not code to copy | `files-batch-rename` |
| 28 | Duplicate files | الملفات المكررة | dupeGuru, Easy Duplicate Finder | `System.IO.Hashing` and `System.Security.Cryptography` in [dotnet/runtime](https://github.com/dotnet/runtime) (MIT). Size first, hash second. dupeGuru is GPL-3.0: name only. Overlaps unpublished 2.5 `duplicate-file-finder` | `files-duplicates` |
| 29 | Split and join files | تقسيم ملف ودمجه | HJSplit, GSplit | `dotnet/runtime` streams. Join only files this tool split, checked with a manifest written at split time | `files-split-join` |
| 30 | Folder checksum | بصمة مجلد | HashTab, ExactFile, SHA256SUMS | `System.Security.Cryptography` in `dotnet/runtime`. A single file hash already exists at `/tools/hashchecker`; this page is the folder manifest. Overlaps unpublished 2.5 `folder-inventory` | `files-checksum` |
| 31 | Folder sync | مزامنة مجلد | FreeFileSync, SyncToy, Syncthing | `dotnet/runtime` copy plus SHA-256 of both sides. Syncthing ([syncthing/syncthing](https://github.com/syncthing/syncthing), MPL-2.0) is a product name here, not a library to embed. One-shot sync, not a background daemon, in the first version | `files-folder-sync` |
| 32 | Empty folders | المجلدات الفارغة | (a common 7-Zip / CCleaner side feature, not a product of its own) | `dotnet/runtime`. List them. Delete only the ones the user ticks | `files-empty-folders` |
| 33 | Who has this file open | من يقفل الملف | LockHunter, Unlocker | Restart Manager via CsWin32, **read-only**. v1 names the process. It does not kill it and does not unlock the file | `files-locks` |
| 34 | Copy with a check | نسخ مع تحقق | TeraCopy, FastCopy | `dotnet/runtime` copy, then SHA-256 of source and destination. FastCopy's public source tree was not used; do not treat a mirrored repo as the engine | `files-copy` |
| 35 | File type from contents | التعرّف على نوع الملف | TrID | Magic-byte table we maintain in the repo, plus `dotnet/runtime`. Do not shell out to TrID. Overlaps unpublished 2.5 `file-signature` | `files-type-id` |
| 36 | Compare two folders | مقارنة مجلدين | WinMerge, Beyond Compare | `dotnet/runtime` names, sizes, and hashes. WinMerge is GPL-2.0: name only. Text diff of two files is tool 42 | `files-folder-compare` |

### Batch 4 — Atlas Documents

PDF merge, split, compress, PDF to Word, PDF page images, and PDF OCR stay on **Waraq** (`/tools/waraq-pdf`). This suite does not take a PDF engine. PDFsharp's current license is AGPL plus a paid alternative ([empira/PDFsharp](https://github.com/empira/PDFsharp)); do not add it. QuestPDF's Community License has its own terms; do not add it without a separate owner decision. iText is AGPL; do not add it.

If a later tool must **read** PDF text, the library to evaluate is [UglyToad/PdfPig](https://github.com/UglyToad/PdfPig) (Apache-2.0). That is not a v1 documents feature.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 37 | Text editor | محرر نص | Notepad++, Sublime Text, VS Code | [icsharpcode/AvalonEdit](https://github.com/icsharpcode/AvalonEdit) (MIT). Notepad++ is GPL-3.0: name only | `docs-text-editor` |
| 38 | Markdown editor | محرر Markdown | Typora, MarkText | AvalonEdit + [xoofx/markdig](https://github.com/xoofx/markdig) (BSD-2-Clause). MarkText ([marktext/marktext](https://github.com/marktext/marktext), MIT) is an app, not the engine | `docs-markdown` |
| 39 | CSV viewer | عارض CSV | Modern CSV, Ron's Editor | [JoshClose/CsvHelper](https://github.com/JoshClose/CsvHelper), dual-licensed **Apache-2.0 OR MS-PL**. Use it under Apache-2.0 and say so in `THIRD-PARTY-LICENSES.md` | `docs-csv` |
| 40 | Spreadsheet viewer | عارض جداول Excel | Microsoft Excel | [ExcelDataReader/ExcelDataReader](https://github.com/ExcelDataReader/ExcelDataReader) (MIT) for `.xls` and `.xlsx`, read-only in v1. Editing later, if ever: [ClosedXML/ClosedXML](https://github.com/ClosedXML/ClosedXML) (MIT). NPOI ([nissl-lab/npoi](https://github.com/nissl-lab/npoi), Apache-2.0) is the fallback only if ExcelDataReader cannot read a file we must support | `docs-spreadsheet` |
| 41 | Word reader | قارئ مستندات Word | Microsoft Word | [dotnet/Open-XML-SDK](https://github.com/dotnet/Open-XML-SDK) (MIT), read-only in v1. This is not a Word clone | `docs-word` |
| 42 | Text diff | مقارنة نصين | WinMerge, Beyond Compare, Meld | [mmanela/diffplex](https://github.com/mmanela/diffplex) (Apache-2.0) | `docs-diff` |
| 43 | Encoding converter | تحويل ترميز النص | Notepad++ "Convert to UTF-8", iconv | `System.Text.Encoding` in `dotnet/runtime`, including windows-1256 for Arabic files. Show a preview before writing. Overlaps unpublished 2.5 `text-file-newlines` | `docs-encoding` |
| 44 | EPUB reader | قارئ EPUB | Calibre, SumatraPDF | [vers-one/EpubReader](https://github.com/vers-one/EpubReader) (Unlicense, as reported by the repo license file). SumatraPDF is GPL-3.0: name only | `docs-epub` |
| 45 | JSON, XML, and YAML | تنسيق JSON وXML وYAML | (browser formatters, Notepad++) | `System.Text.Json` and `System.Xml` in `dotnet/runtime` (MIT). YAML: [aaubry/YamlDotNet](https://github.com/aaubry/YamlDotNet) (MIT; the repo now lives at YamlDotNet/YamlDotNet). Format and check only. Overlaps unpublished 2.5 `json-format` and `xml-format` | `docs-structured-text` |
| 46 | Subtitle editor | محرر الترجمة | Subtitle Edit, Aegisub | SRT and VTT are plain text: parse them in our code for v1. [SubtitleEdit/subtitleedit](https://github.com/SubtitleEdit/subtitleedit) is MIT as of the license file read on 12 December 2026; reuse a file from it only after reading the header at the pinned commit. Shift preview can call the LGPL FFmpeg build. The old "Atlas Subtitles" idea in `docs/ROADMAP.md` lands here, and it is still not started | `docs-subtitles` |
| 47 | Font viewer | عارض الخطوط | NexusFont | Installed fonts via DirectWrite / WPF, preview rendered with SkiaSharp (MIT) so Arabic shaping is visible | `docs-fonts` |
| 48 | Open an .eml file | فتح رسالة بريد محفوظة | (Outlook, Thunderbird "open eml") | [jstedfast/MimeKit](https://github.com/jstedfast/MimeKit) (MIT) to **read** the file. Do not send mail and do not add MailKit for this tool | `docs-eml` |

### Batch 5 — Atlas Images

Tools 8–10 already convert, resize, and recompress common formats. This suite is the rest of the image work. Do not upgrade ImageSharp to 3.x.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 49 | Remove background | إزالة خلفية الصورة | remove.bg, Photoshop | **Already shipped.** [atlas-bg-remover](https://github.com/abdelaziz-maysara-hm/atlas-bg-remover). Its README names the local models (IS-Net and U²-Net / U²-Netp as Apache-2.0, BiRefNet-lite as MIT) and `onnxruntime`. Do not start a C# port and do not add a second model download | `atlas-bg-remover` |
| 50 | Crop and rotate | قص الصورة وتدويرها | IrfanView, Paint.NET | ImageSharp 2.1.11. Honor EXIF orientation | `images-crop-rotate` |
| 51 | Watermark | علامة مائية على الصورة | FastStone, Ashampoo Photo Watermark | SkiaSharp (MIT). Not ImageSharp.Drawing | `images-watermark` |
| 52 | HEIC and AVIF converter | تحويل HEIC وAVIF | iMazing HEIC Converter, CopyTrans | [dlemstra/Magick.NET](https://github.com/dlemstra/Magick.NET) (Apache-2.0) with ImageMagick ([ImageMagick/ImageMagick](https://github.com/ImageMagick/ImageMagick), ImageMagick License). HEIC needs [strukturag/libheif](https://github.com/strukturag/libheif) (**LGPL-3.0**). Ship libheif as its own DLL, dynamic-link only, and put the LGPL text plus the source offer in `THIRD-PARTY-LICENSES.md` | `images-heic` |
| 53 | EXIF viewer and remover | بيانات الصورة وبياناتها المخفية | ExifTool, and the Windows Properties details pane | [drewnoakes/metadata-extractor-dotnet](https://github.com/drewnoakes/metadata-extractor-dotnet) (Apache-2.0) to read. To strip, re-encode with ImageSharp 2.1.11 and show a before/after of which tags disappeared. ExifTool is not the engine | `images-exif` |
| 54 | Collage | تجميع صور في صفحة | (TurboCollage and similar) | ImageSharp 2.1.11 | `images-collage` |
| 55 | Text on an image | كتابة على الصورة | (any meme-caption and photo-caption tool) | SkiaSharp (MIT), with an Arabic font that actually shapes (bundle a SIL Open Font License face such as Amiri or Noto Naskh and record that license too) | `images-caption` |
| 56 | Icon converter | تحويل الأيقونات | (ICO converters bundled with icon editors) | Magick.NET (Apache-2.0) for `.ico` read and write. ImageSharp 2.1.11 does not have to be the ICO codec | `images-icon` |
| 57 | SVG to PNG | تحويل SVG إلى PNG | (browser "export SVG", Inkscape) | [wieslawsoltes/Svg.Skia](https://github.com/wieslawsoltes/Svg.Skia) (MIT) + SkiaSharp (MIT). Do not take svg-net/SVG just because it exists: that repo is MS-PL, and Svg.Skia is the permissive path | `images-svg` |
| 58 | Palette from an image | ألوان الصورة | (Coolors eyedropper, design tools) | ImageSharp 2.1.11 pixel sampling. Quantize in our code. No network call | `images-palette` |
| 59 | Duplicate photos | الصور المكررة بالشكل | (visipics, Awesome Duplicate Photo Finder) | [Coenm/ImageHash](https://github.com/Coenm/ImageHash) (MIT). Pin a release that still supports ImageSharp 2.x. Exact-byte duplicates stay in tool 28 | `images-duplicate-photos` |
| 60 | Compare two images | مقارنة صورتين | (Beyond Compare image view) | WPF plus ImageSharp 2.1.11. A slider, and a simple difference view. Do not claim a forensic result | `images-compare` |

### Batch 6 — Atlas System

This is the honest half of what people hope to get from CCleaner, Wise Care, and Advanced SystemCare. It lists real files, real processes, and real registry **values the user can read**. It does not scan for "registry errors", it does not find threats, it does not update drivers, and it does not show a fake score.

The existing false-positive decision still applies (see `docs/ROADMAP.md`, Windows programs, item 5): no privacy wiper, no shredder, no local-network scanner.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 61 | Temporary files | حذف الملفات المؤقتة | BleachBit, CCleaner disk cleaner | `dotnet/runtime`. v1 may offer only the user temp folder and the process temp folder, paths shown in a list, nothing deleted until the user confirms that list. BleachBit is GPL-3.0: name only. No registry cleaner | `system-temp-cleanup` |
| 62 | Installed programs | البرامج المثبّتة | Revo Uninstaller, Geek Uninstaller, Apps & Features | The uninstall registry keys via `Microsoft.Win32.Registry` in `dotnet/runtime`. The only action is to start the publisher's own uninstaller. No "leftover scanner" | `system-installed-programs` |
| 63 | Process viewer | العمليات الجارية | Process Explorer, System Informer, Task Manager | `System.Diagnostics.Process` plus Toolhelp via CsWin32, read-only. [winsiderss/systeminformer](https://github.com/winsiderss/systeminformer) is MIT as of `LICENSE.txt` read on 12 December 2026, and it is an application: do not embed it. A driver or a kernel component is out of scope | `system-processes` |
| 64 | Services | خدمات ويندوز | services.msc | `System.ServiceProcess.ServiceController` in `dotnet/runtime`, **read-only** in v1. Starting and stopping services waits for a later version with a confirm step | `system-services` |
| 65 | Hosts file | ملف hosts | HostsMan, the Windows hosts file | Read and write `%SystemRoot%\System32\drivers\etc\hosts` with a timestamped backup beside it before the first save. Admin rights are required to save; say that before the user edits. Overlaps unpublished 2.5 `hosts-validator`, which only checks | `system-hosts` |
| 66 | Environment variables | متغيرات البيئة | Rapid Environment Editor | `Environment` and the Environment registry keys in `dotnet/runtime`. PATH is part of this tool, not a second tool. Preview the new PATH | `system-environment` |
| 67 | Scheduled tasks | المهام المجدولة | Task Scheduler | [dahall/TaskScheduler](https://github.com/dahall/TaskScheduler) (MIT), read-only in v1 | `system-tasks` |
| 68 | System information | معلومات الجهاز | Speccy, CPU-Z, HWiNFO | WMI through `System.Management` in `dotnet/runtime`: processor name, RAM, disks, OS build. [LibreHardwareMonitor/LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) is MPL-2.0: do not link it for v1. No motherboard flashing, no timings | `system-info` |
| 69 | Context-menu viewer | قائمة زر الفأرة الأيمن | ShellMenuView, Easy Context Menu | Registry reads via `dotnet/runtime`, read-only in v1. Do not delete shell extensions in the first version | `system-context-menu` |
| 70 | Broken shortcuts | اختصارات لا تصل إلى ملف | (a common cleanup extra) | Parse `.lnk` targets. WPF and the Shell link API via CsWin32. List only. The user deletes | `system-shortcuts` |
| 71 | Wake-on-LAN | إيقاظ جهاز بالشبكة | NirSoft WakeMeOnLAN, Depicus | One magic packet to a MAC the user types, UDP via `dotnet/runtime`. Not a scanner. NirSoft tools are freeware, not a library | `system-wol` |
| 72 | Disk health (basic) | حالة القرص | CrystalDiskInfo | WMI `MSStorageDriver_FailurePredictStatus` via `System.Management`. v1 shows the Windows failure-prediction flag, not a decoded SMART attribute table. [hiyohiyo/CrystalDiskInfo](https://github.com/hiyohiyo/CrystalDiskInfo) is MIT and is the reference app; do not port its ATA passthrough in v1. [smartmontools/smartmontools](https://github.com/smartmontools/smartmontools) is GPL-2.0: name only | `system-smart` |
| 73 | Firewall rules (view) | عرض قواعد الجدار الناري | Windows Firewall with Advanced Security | The firewall policy API via [dahall/Vanara](https://github.com/dahall/Vanara) (MIT) or CsWin32, **read-only**. Creating or deleting a rule is not in v1 | `system-firewall-view` |
| 74 | Drives and free space | الأقراص والمساحة الحرة | This PC, WinDirStat's summary line | `DriveInfo` in `dotnet/runtime`. Folder trees are tool 24. This page is the volume list: letter, format, capacity, free space | `system-drives` |

Startup programs already have a page: `/tools/startup` inside NetSec Atlas Tools. Do not build a second one here.

### Batch 7 — Atlas Productivity

Password generation and the breach check stay at `/tools/passwordcheck`. Wi-Fi QR stays at `/tools/wifiqr`. Base64, hex, URL encoding, timestamps, JWT, and the regex tester stay in NetSec Atlas Tools. Do not rebuild them.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 75 | QR code generator | مولّد رمز QR | (goqr, any "QR generator") | [Shane32/QRCoder](https://github.com/Shane32/QRCoder) (MIT; `codebude/QRCoder` redirects here). General QR, not a second Wi-Fi QR | `prod-qr-generator` |
| 76 | Read a QR or barcode | قراءة رمز QR | (phone camera, ZXing-based apps) | [micjahn/ZXing.Net](https://github.com/micjahn/ZXing.Net) (Apache-2.0), from an image file or a screenshot the user picks. No camera loop in v1 | `prod-qr-reader` |
| 77 | Unit converter | محوّل الوحدات | (Convert for Windows, and the built-in calculator converter) | Our code on `dotnet/runtime`. Length, mass, temperature, and data size. Data size must say whether the unit is 1000 or 1024 | `prod-units` |
| 78 | Time-zone planner | تخطيط المناطق الزمنية | (World Time Buddy, Every Time Zone) | `TimeZoneInfo` in `dotnet/runtime`. No network lookup of "my city" | `prod-timezones` |
| 79 | Pomodoro timer | مؤقت بومودورو | (Marinara, Focus To-Do) | WPF timers in our code. A local notification only | `prod-pomodoro` |
| 80 | Alarm and stopwatch | منبّه وساعة إيقاف | the Windows Clock app | WPF timers. The alarm fires only while the program is running; say that | `prod-alarm` |
| 81 | Text snippets | اختصارات نص يكتبها المستخدم | TextExpander, Espanso | Our code plus a keyboard hook via CsWin32. Espanso is GPL-3.0: name only. Snippets live in a local file. This hook is a common Defender false positive: the Windows gate includes a Defender scan of the built exe, and we do not ship if it is flagged until the owner has looked at the result | `prod-snippets` |
| 82 | Character map | خريطة المحارف | Windows Character Map, BabelMap | `dotnet/runtime` plus the installed fonts. Copy the character, the code point, and the UTF-8 bytes. Overlaps unpublished 2.5 `unicode-inspector` | `prod-characters` |
| 83 | Color converter | تحويل رموز الألوان | (design-tool color pickers) | Colourful (MIT) for the conversion. This one types hex, RGB, and HSL. The screen eyedropper is tool 17 | `prod-color` |
| 84 | Transfer speed of a URL | سرعة تنزيل رابط | Speedtest by Ookla, Fast.com | `HttpClient` in `dotnet/runtime`. The only request is a URL the user pastes. No bundled test server, no account, no result uploaded. Refuse file:// and non-http(s) | `prod-transfer-speed` |
| 85 | Scratch notes | ملاحظات سريعة | Sticky Notes, Simplenote | Plain text files in a folder the user chooses. `dotnet/runtime`. This is not a second Markdown editor (that is tool 38) and it does not sync | `prod-notes` |
| 86 | Calculator with a tape | آلة حاسبة بسجل | Windows Calculator, SpeedCrunch | Our code. The tape is a local list of what was just calculated. No currency-rate download | `prod-calculator` |
| 87 | Date calculator | حساب التواريخ | (timeanddate calculators) | `DateTime` in `dotnet/runtime`. Days between two dates, and add or subtract days. Say which calendar: Gregorian | `prod-dates` |
| 88 | Keep the computer awake | إبقاء الجهاز مستيقظًا | Caffeine, PowerToys Awake | `SetThreadExecutionState` via CsWin32. A visible on/off state. Turning it off restores normal sleep. PowerToys Awake is the behavior reference; do not vendor PowerToys | `prod-keep-awake` |

### Batch 8 — Atlas Disk

Anything that writes a raw device or deletes partitions can destroy the Windows disk. v1 of this suite is read-only, plus the folder backup (tool 93), which writes only to a folder the user picks. Tool 91 (USB image writer) is in the catalog so the page and the safety rules exist, and it is **not** in the first tag of Atlas Disk.

| # | Tool | العربية | Equivalents | Engine | Slug |
| --- | --- | --- | --- | --- | --- |
| 89 | ISO inspector | فحص ملف ISO | 7-Zip's ISO open, WinRAR open | [DiscUtils/DiscUtils](https://github.com/DiscUtils/DiscUtils) (MIT). List files and show size. Do not burn | `disk-iso` |
| 90 | VHD and VHDX inspector | فحص أقراص VHD | Disk Management's attach as read-only, 7-Zip | DiscUtils (MIT), read-only. Do not create or compact a virtual disk in v1 | `disk-vhd` |
| 91 | USB image writer | كتابة صورة قرص على USB | Rufus, balena Etcher, Ventoy | Our writer, after tool 89 has listed the image. Rufus is GPL-3.0 ([pbatard/rufus](https://github.com/pbatard/rufus)): name only. Ventoy is GPL-3.0: name only. Etcher ([balena-io/etcher](https://github.com/balena-io/etcher), Apache-2.0) is the safety-UX reference (it is an Electron app: do not vendor it). **Not in the first tag.** See the safety gate below | `disk-image-writer` |
| 92 | Partition map | خريطة أقسام القرص | Disk Management, MiniTool Partition Wizard, EaseUS | `IOCTL_DISK_GET_DRIVE_LAYOUT_EX` via CsWin32, or Vanara (MIT), **read-only**. No resize, create, or delete | `disk-partitions` |
| 93 | Folder backup | نسخ احتياطي لمجلد | Macrium Reflect (file backup), AOMEI Backupper | `dotnet/runtime` copy into a folder the user picks, then SHA-256 of each file. This is not a disk image and it does not touch the boot sector. Macrium and AOMEI are commercial names only | `disk-folder-backup` |
| 94 | BitLocker status | حالة BitLocker | `manage-bde -status` | WMI / the BitLocker status API via CsWin32, **read-only**. Show on, off, or unknown. Do not display recovery passwords and do not turn BitLocker on or off | `disk-bitlocker-status` |
| 95 | Space by file type | المساحة حسب نوع الملف | TreeSize's extension view, WizTree | `dotnet/runtime` walk, grouped by extension. The folder tree is tool 24 | `disk-type-breakdown` |
| 96 | USB device list | أجهزة USB المتصلة | Rufus's device dropdown | SetupAPI or the volume list via Vanara (MIT) or CsWin32, read-only. Name, size, and letter. This is the list tool 91 will later refuse to confuse with the system disk | `disk-usb-devices` |
| 97 | NTFS permissions | أذونات مجلد | the Security tab in Explorer, icacls | `System.Security.AccessControl` in `dotnet/runtime`, **read-only**. v1 does not change an ACL | `disk-permissions` |
| 98 | Long paths | المسارات الأطول من الحد | (a common robocopy failure) | `dotnet/runtime` enumeration with long-path aware APIs. List paths over 260 characters and Windows reserved names. Do not rename them automatically | `disk-long-paths` |
| 99 | Mark of the Web | إزالة علامة «جاء من جهاز آخر» | Explorer's Unblock checkbox | The `Zone.Identifier` alternate data stream via `dotnet/runtime`. List every file first. Remove the stream only for the files the user ticks. Never recurse a whole disk by default | `disk-unblock` |
| 100 | Restore points | نقاط استعادة النظام | System Restore | The System Restore WMI class via `System.Management`, **read-only**. List description and time. Do not create, delete, or restore | `disk-restore-points` |

USB image writer gate (tool 91), all of these, before any release that contains it:

1. The default action is a dry run that prints the target and writes nothing.
2. Refuse the disk Windows is running from. Refuse any disk that contains the Windows directory.
3. Show the disk model, size, and letter, and require the user to type the letter. A click is not enough.
4. The Windows test uses a file-backed virtual disk. It does not use a developer's real USB stick as the only test, and it never uses the CI machine's system disk.
5. The first published build that includes the writer is a separate tag from the read-only Atlas Disk release, so a bug in the writer cannot ship inside the read-only tools.

---

## 4. Engines and licenses

Our suite code is MIT, same as `desktop/LICENSE`. Third-party code keeps its own license. Every suite repo has `THIRD-PARTY-LICENSES.md` listing the library, the SPDX identifier, the version or commit, the upstream URL, and whether it is linked, shipped as a DLL, or run as a separate exe.

Checked on 12 December 2026:

| Engine | Use it for | License we saw | Do not |
| --- | --- | --- | --- |
| [FFmpeg/FFmpeg](https://github.com/FFmpeg/FFmpeg) | Tools 1–7, 12, 20, and subtitle preview | **LGPL-2.1-or-later** unless configured with `--enable-gpl`, in which case the build becomes **GPL-2.0-or-later**. `LICENSE.md` on master says this in those words | Do not pass `--enable-gpl`. That switches on GPL pieces, including typical libx264 / libx265 builds. H.264 in an LGPL build means OpenH264 or another LGPL-compatible encoder, and the UI must not pretend a GPL encoder is included. Ship `ffmpeg.exe` and `ffprobe.exe` **beside** the app. Do not statically link FFmpeg into the exe. Do not commit the binaries. CI downloads or builds them. Record the exact FFmpeg version and the configure flags in `THIRD-PARTY-LICENSES.md`, and keep the corresponding FFmpeg source available (LGPL requires that for the binary you ship) |
| [SixLabors/ImageSharp](https://github.com/SixLabors/ImageSharp) tag **v2.1.11** | Tools 8–11, 13, 18, 20, 50, 54, 58, 60 | **Apache-2.0**. Confirmed by reading `LICENSE` on tag `v2.1.11` | Do not reference 3.x. Current `main` is the Six Labors Split License, which is not Apache-2.0. Do not add ImageSharp.Drawing: tags v2.1.0 and v2.1.7 of [SixLabors/ImageSharp.Drawing](https://github.com/SixLabors/ImageSharp.Drawing) are already the Split License. Drawing and text go through SkiaSharp |
| [mono/SkiaSharp](https://github.com/mono/SkiaSharp) | Annotation, watermark, caption, SVG render, font preview | **MIT**, wrapping Skia (BSD-3-Clause) | Re-read `LICENSE.md` at the pinned commit. Ship Skia's license text too |
| [dlemstra/Magick.NET](https://github.com/dlemstra/Magick.NET) | HEIC/AVIF and ICO | **Apache-2.0**. ImageMagick itself is the [ImageMagick License](https://github.com/ImageMagick/ImageMagick) (permissive, attribution required) | A build that includes libheif is also LGPL-3.0 for that library. Dynamic link. Do not static-link |
| [strukturag/libheif](https://github.com/strukturag/libheif) | HEIC/AVIF inside the Magick build | **LGPL-3.0** for the library (`COPYING` on master). Sample apps are MIT; we do not ship those | No static link. License text and source offer in `THIRD-PARTY-LICENSES.md` |
| [naudio/NAudio](https://github.com/naudio/NAudio) | Playback, waveform, microphone | **MIT** | |
| [adamhathcock/sharpcompress](https://github.com/adamhathcock/sharpcompress) | Archives | **MIT** for the repository. RAR unpack is extract-only | Creating RAR files is out. Read the RAR source headers at the pinned commit |
| [microsoft/CsWin32](https://github.com/microsoft/CsWin32) | Win32 P/Invoke | **MIT** | |
| [microsoft/CsWinRT](https://github.com/microsoft/CsWinRT) | WinRT, including Windows.Graphics.Capture | **MIT** | |
| [dahall/Vanara](https://github.com/dahall/Vanara) | Shell, firewall, device enumeration | **MIT** | |
| [dahall/TaskScheduler](https://github.com/dahall/TaskScheduler) | Scheduled tasks | **MIT** | Read-only wrapper in v1 |
| [dotnet/runtime](https://github.com/dotnet/runtime) | BCL: files, crypto, HTTP, WMI, registry, encoding, ZIP helpers in the BCL if we use them | **MIT** | `System.IO.Compression` is fine for simple zip. Richer archives stay on SharpCompress |
| [CommunityToolkit/dotnet](https://github.com/CommunityToolkit/dotnet) `CommunityToolkit.Mvvm` | MVVM, if the suite wants a toolkit | **MIT** (`License.md`) | A UI theme library is optional. Arabic RTL is mandatory. Do not adopt [lepoco/wpfui](https://github.com/lepoco/wpfui) (MIT) or any other theme until a Windows test shows Arabic RTL still works on every screen |
| [tesseract-ocr/tesseract](https://github.com/tesseract-ocr/tesseract) and [charlesw/tesseract](https://github.com/charlesw/tesseract) | OCR | Both **Apache-2.0** | Trained data has its own files and licenses. Record the exact `tessdata` files you ship. Do not ship a data file whose license you have not read |
| [DiscUtils/DiscUtils](https://github.com/DiscUtils/DiscUtils) | ISO, VHD, VHDX read | **MIT** | Read-only |
| [FlaUI/FlaUI](https://github.com/FlaUI/FlaUI) | UI tests, same pattern as `desktop/tests` | **MIT** | Test-only dependency |

Libraries we looked up in order to reject them:

| Library | Why it is not the engine |
| --- | --- |
| PDFsharp / MigraDoc ([empira/PDFsharp](https://github.com/empira/PDFsharp)) | Current `LICENSE` is AGPL-3.0 plus a commercial license. Waraq already covers PDF |
| QuestPDF | Dual community / paid license with its own eligibility rules. Not a default dependency |
| iText 7 | AGPL |
| ImageSharp 3.x and ImageSharp.Drawing | Six Labors Split License, not Apache-2.0 |
| TagLib# ([mono/taglib-sharp](https://github.com/mono/taglib-sharp)) | LGPL-2.1. Use atldotnet (MIT) if audio tags are needed |
| 7-Zip, OBS, ShareX, Shotcut, HandBrake, Audacity, Notepad++, WinMerge, Ditto, dnGrep, BleachBit, Rufus, Ventoy, dupeGuru, SumatraPDF, Greenshot, LibreHardwareMonitor | GPL or MPL apps. They are equivalents or references. Linking them would pull the suite off MIT |
| PdfiumViewer ([pvginkel/PdfiumViewer](https://github.com/pvginkel/PdfiumViewer)) | Apache-2.0 but the repository is archived. Not a new dependency. PDF stays with Waraq |
| yt-dlp | Unlicense, and still not a product we ship. See exclusions |

HandBrake's compiled builds are GPL-2.0 (`LICENSE` on master: "a compiled HandBrake build is licensed under GPLv2"). It is the right **name** on the video-converter page and the wrong thing to link.

---

## 5. Engineering and publishing standards

### Stack

- C# and WPF.
- The Batch 1 README and this plan name **.NET 8**. On 10 November 2026 .NET 8 left Microsoft's support window. NetSec Atlas Tools in this repo already targets **.NET 10 LTS** (`net10.0`). Before the first `.csproj` in `atlas-media-studio`, the owner confirms one of these two: stay on `net8.0` as the README says, or target `net10.0` so the new suites match the flagship and a supported runtime. Do not target `net9.0` (it is not LTS).
- One solution per suite repo. Do not add suite projects under `desktop/` in Tech-Insights. That tree is NetSec Atlas Tools.
- Arabic and English UI, with RTL when the language is Arabic. Copy is written independently in each language. A translated sentence is not good enough; the existing note on `desktop-tool-pages.json` is the rule.
- No account, no telemetry, no ads, no offers, no bundled other software, no "you have 42 registry errors".
- Offline, except a tool whose job is a network call the user starts (tools 71 and 84). Those calls are written on the page.
- 100% free. No trial, no watermark added by us, no locked "pro" button.

### What does not go in git

No `.exe`, no `.zip`, no `ffmpeg.exe`, no model weights, no `tessdata`, no built installer. `.gitignore` in the suite repo must say so. Binaries are produced by GitHub Actions on `windows-latest` (x64) and attached to a GitHub Release only after the tests below pass. The site copies from that release into `https://netsecatlas.com/downloads/` the same way it already copies `NetSecAtlasTools.exe` and `WaraqPDF.exe`. A pull request in **this** repo updates the page, the file name, the byte size, and the SHA-256. It does not commit the exe.

v1 of each suite is x64. ARM64 can follow the flagship later. Do not block the first media release on a second architecture.

### Windows testing gate

This is mandatory before any suite `.exe` is copied to `https://netsecatlas.com/downloads/`. A green build on a Linux agent is not the gate. A test that mocks the UI is not the gate.

On a real Windows x64 machine (the GitHub-hosted `windows-latest` runner counts if it launches the real exe):

1. The workflow builds the exe from the tag that will be published.
2. A launch test starts that exe and sees a window.
3. Every tool in that version is exercised: open it, run it on a sample input, check the output. FlaUI is already how `desktop/tests/NetSecAtlasTools.UiTests` does this. Follow that pattern.
4. Do the same in Arabic and in English. RTL layout gets a look, not only a string check.
5. For tools that delete, write a device, or change the registry (61, 65, 66, 91, 99), the automated test uses a temp directory or a file-backed disk. It does not clean the runner's real user profile and it does not write a USB device.
6. Publish the SHA-256 of the exact exe the tests ran. The page on the site shows that hash and how to run `Get-FileHash`. Do not tell visitors to click past SmartScreen. The site change on 10 December 2026 already replaced that advice with hash checking; keep it that way.
7. The exe is unsigned until the owner signs it. Say that it is unsigned. Do not claim SmartScreen reputation we do not have.

If the Windows run is red, the release is not created. Fix the failure. Do not publish a locally built exe that CI did not produce.

### Handoff files in every suite repo

A developer who has not seen this conversation should be able to clone the suite and know what to do. Each suite repo contains:

| File | What it holds |
| --- | --- |
| `README.md` | What the suite is, the v1 tool list, how to build, how to run the Windows tests, the download name, and a link back to this document |
| `ROADMAP.md` | Tools in this suite that are not in the current tag, and the safety limits (read-only, no RAR create, no GPL FFmpeg) |
| `CHANGELOG.md` | User-visible changes. The first commit can be an empty "Unreleased" heading. Do not invent a 1.0 changelog before 1.0 exists |
| `THIRD-PARTY-LICENSES.md` | The table in section 4, filled with the versions actually restored, plus FFmpeg configure flags and the LGPL source offer |
| `LICENSE` | MIT for our code |

This Tech-Insights repository keeps the master catalog (this file). Suite repos do not each carry a divergent copy of the 100. They link here.

### Landing pages

When the exe is ready, the site change:

- Adds `/ar/tools/<slug>` and `/en/tools/<slug>` with the slug in this catalog.
- Puts independent Arabic and English title, description, and body. The meta title stays short. Do not translate one language into the other.
- Names the commercial equivalent as a thing people compare, and states that we are not that vendor.
- Points the download at `https://netsecatlas.com/downloads/` plus the SHA-256 file.
- Does not edit `sitemap.xml` by hand.
- Does not add the page in the same commit as unfinished suite code. Suite code lives in the suite repo. The site change lands here after the release artifact exists.

### Exclusions

These are searched, and they are still not in the 100. Do not add them as an eleventh tool in a suite because the list "feels short".

| Left out | Why |
| --- | --- |
| A second PDF editor | Waraq PDF already ships this. PDFsharp on current master is AGPL |
| Another subnet calculator, port list, hash of one file, password generator, Wi-Fi QR, JWT decoder, regex tester, SPF/DMARC/DKIM, TLS checker | Already in NetSec Atlas Tools. Link the existing `/tools/<id>` page |
| YouTube and other site downloaders | Not a product this site ships, including yt-dlp |
| Torrent client | Not a product this site ships |
| Registry cleaner, driver updater, "PC optimizer", fake infection scanner | Scareware pattern. Tool 61 is temp files with a preview, nothing else |
| File shredder, secure wipe | Already deferred in `docs/ROADMAP.md` because of Defender false positives |
| File undelete / data recovery (Recuva and similar) | Easy to get wrong, easy to flag, easy to destroy the only copy of a deleted file. Needs its own owner decision, not a slot in Batch 8 |
| Full-disk encryption | Same deferred list. VeraCrypt's license is the TrueCrypt-derived text, not a reason to start a crypto project |
| Password vault | Do not invent a vault format. KeePassXC is GPL-2.0-or-later. Generation stays at `/tools/passwordcheck` |
| Antivirus, VPN client, remote desktop, Wi-Fi password dumper, keylogger, cracker | Out of scope for a general-purpose free desktop suite |
| Startup manager | Already `/tools/startup` |

### Overlap with NetSec Atlas Tools 2.5 source

`desktop/docs/TOOL-CATALOG-2.5.md` describes 66 offline utilities that are **in source** and are **not** the public 2.4.0 download. Where a row above names one of those ids, keep both: the small text utility can stay inside the security app, and the suite owns the consumer window. Do not delete 2.5 tools as part of starting a suite. Do not wait for a 2.5 release before building Atlas Media Studio.

---

## 6. Batch 1 handoff

The next developer builds **only** tools 1–10, in [abdelaziz-maysara-hm/atlas-media-studio](https://github.com/abdelaziz-maysara-hm/atlas-media-studio).

1. Read this file and the suite README. Confirm `net8.0` or `net10.0` with the owner before adding a project file (section 5).
2. Add the MIT `LICENSE`, `.gitignore` that rejects binaries, `README.md`, `ROADMAP.md`, `CHANGELOG.md`, and an empty `THIRD-PARTY-LICENSES.md` you fill as dependencies land.
3. WPF shell: a list of the ten tools, Arabic and English, RTL, a sample button per tool. No extra tools "while you are here".
4. FFmpeg: LGPL build, separate exe, version and configure flags written down. One wrapper used by tools 1–7. Fail with the FFmpeg error text, not an empty window.
5. ImageSharp pinned to **2.1.11** for tools 8–10. Add a package lock or a `PackageReference` version so a restore cannot float onto 3.x.
6. NAudio only where tool 7 needs a waveform.
7. Tests on Windows x64: build, launch, and one sample run per tool (a tiny generated video, a wav, a png). Commit the tiny samples if they are yours to commit. Do not commit FFmpeg.
8. Tag only after that run is green. Then, in **this** repo, add the ten pages and the download metadata in a follow-up change. Do not add the pages first.

Suggested order inside the ten: FFmpeg wrapper, then converter (1), compressor (2), trimmer (3), merger (4), extract audio (5), audio converter (6), audio trimmer (7), then the three ImageSharp tools (8–10). Each of those is usable on its own if the batch has to stop early. Stopping after tool 1 is a releasable converter. Stopping after tool 7 is the video and audio half. Do not tag 1.0 until all ten have passed the gate, and do not hide a half-finished tool behind a disabled button in a 1.0 tag.

Out of Batch 1 on purpose: screen recording, GIF, HEIC, background removal, downloaders, a video editor timeline, subtitles, and anything in batches 2–8.
