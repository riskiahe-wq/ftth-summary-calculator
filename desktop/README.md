# Desktop app (WinForms + WebView2)

Pembungkus native untuk `../web/ftth-line-summary-calculator-v1-4.html`.

| File | Fungsi |
|---|---|
| `FtthCalc.csproj` | proyek `net10.0-windows`, versi 1.4.0, ikon, embedded resource |
| `Program.cs` | entry point, single-instance (`Local\FTTH.LineSummary.Calculator.v14`), error dialog |
| `MainForm.cs` | host WebView2, jembatan `window.print` → dialog cetak, dialog *Save As* untuk CSV, ekstrak resource |
| `jszip.min.js` | JSZip 3.10.1, ditanam supaya import KMZ jalan tanpa internet |
| `app.ico` | ikon aplikasi |
| `make-icon.ps1` | pembuat `app.ico` (PowerShell + System.Drawing) |

HTML **tidak** disalin ke folder ini: `FtthCalc.csproj` memakai
`..\web\ftth-line-summary-calculator-v1-4.html` sebagai embedded resource bernama `app.html`.
Jadi edit HTML di `web/`, lalu build ulang.

## Build

Dari root repo:

```powershell
dotnet publish desktop/FtthCalc.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o out
```

Hasil: `out/FTTH-Line-Summary-Calculator.exe` (±49 MB, single file, tanpa install .NET).

## Perilaku saat dijalankan

1. Mengekstrak `app.html` + `jszip.min.js` ke `%LOCALAPPDATA%\FTTH-Line-Summary\`.
2. Membuat profil WebView2 di `%LOCALAPPDATA%\FTTH-Line-Summary\WebView2`.
3. Memuat `app.html` lewat `file://` (jadi `input type=file` dan drag-drop KMZ tetap normal).

Kalau WebView2 Runtime tidak ada, muncul dialog error yang menyebutkannya.