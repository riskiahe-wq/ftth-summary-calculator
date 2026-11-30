# FTTH Line Summary Calculator

Rekap jaringan FTTH dari file **KMZ/KML** menjadi satu tabel ringkas: Homepass (cover/uncover), FAT & boundary FAT, pole (new/existing per jenis), panjang route & cable, slack, serta **Sling Wire dalam meter**.

Tersedia dua bentuk yang isinya identik:

| Bentuk | Untuk siapa | Cara pakai |
|---|---|---|
| **Aplikasi Windows (.exe)** | kerja harian, dibagikan ke tim | dobel-klik, tanpa install |
| **Halaman HTML tunggal** | buka di browser / hosting statis | buka `web/ftth-line-summary-calculator-v1-4.html` |

![Tampilan aplikasi](docs/screenshot.png)

## Fitur

- **Deteksi format otomatis** â€” CLUSTER (folder `LINE A`, `LINE B`, â€¦) dan SUBFEEDER (folder `JOINT CLOSURE`, `CABLE`).
- **Rekap per FDT & LINE**, termasuk penggabungan beberapa file KMZ dalam satu project.
- **Rincian pole per jenis** (7-2.5, 7-3, 7-4, 9-4, EMR, PARTNER) dengan subtotal New / Existing / Total.
- **Sling Wire dalam meter** â€” panjang diambil dari deskripsi (`Total Route`, `Panjang`), lalu angka di akhir nama objek, lalu panjang geometri garis KML (haversine). Jumlah objeknya tetap ditampilkan sebagai subteks.
- **Quality check** â€” FAT vs Boundary FAT, pemetaan FDT, objek sling wire tanpa panjang, dsb.
- **Export CSV** dan **Cetak / PDF** (di aplikasi: dialog cetak Windows, bisa *Save as PDF*).
- **Offline** â€” di aplikasi, JSZip ditanam di dalam exe sehingga import KMZ tidak butuh internet.

## Unduh & jalankan

1. Buka tab **[Releases](https://github.com/riskiahe-wq/ftth-summary-calculator/releases)** di repo ini, unduh `FTTH-Line-Summary-Calculator.exe`.
2. Dobel-klik. Windows 10/11 + WebView2 Runtime (bawaan Edge) â€” tidak perlu install .NET.
3. **+ Import KMZ / KML** (atau tarik-lepas file ke jendela) â†’ rekap langsung muncul.

> Exe Â±49 MB karena .NET dibundel di dalamnya (self-contained). File build tidak di-commit ke repo â€” lihat `.gitignore`.

## Struktur repo

```
web/
  ftth-line-summary-calculator-v1-4.html   # aplikasi versi web (sumber kebenaran UI)
  archive/ftth-line-summary-calculator-v1-3.html
desktop/
  FtthCalc.csproj      # proyek WinForms + WebView2 (net10.0-windows)
  Program.cs           # entry point, single-instance, error dialog
  MainForm.cs          # host WebView2, jembatan print, dialog simpan CSV
  jszip.min.js         # JSZip 3.10.1 (offline KMZ)
  app.ico              # ikon aplikasi
  make-icon.ps1        # skrip pembuat ikon
docs/screenshot.png
.github/workflows/build-exe.yml
```

`desktop/FtthCalc.csproj` mengambil HTML **langsung** dari `web/` sebagai embedded resource â€” jadi cukup edit satu file HTML, lalu build ulang.

## Build sendiri

Prasyarat: Windows + [.NET SDK 10](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/riskiahe-wq/ftth-summary-calculator.git
cd ftth-line-summary-calculator

dotnet publish desktop/FtthCalc.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o out
```

Hasil: `out/FTTH-Line-Summary-Calculator.exe` (single file).

## CI

`.github/workflows/build-exe.yml`:

- setiap push ke `main` â†’ build exe, tersedia sebagai **artifact** di halaman Actions;
- setiap push tag `v*` â†’ build + otomatis menempelkan exe ke **Release**.

Rilis baru cukup:

```powershell
git tag v1.4.0
git push origin v1.4.0
```

## Riwayat versi

- **v1.4** â€” Sling Wire dihitung dalam meter (sebelumnya jumlah objek); kolom & CSV `Sling Wire (m)` + `Sling Wire Segmen`; aplikasi desktop (.exe) pertama.
- **v1.3** â€” rekap cluster & subfeeder, rincian pole per jenis (arsip di `web/archive/`).

## Lisensi

Belum ditentukan. Tambahkan file `LICENSE` (mis. MIT) bila repo ini akan dibuka untuk umum.