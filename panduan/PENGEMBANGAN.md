# Arsitektur dan kontribusi

Deskcabin memisahkan logika tugas dari cara tiap sistem operasi menggambar antarmuka. Ketiga aplikasi memakai inti Rust, format SQLite dan aturan validasi yang sama. Tiap sistem menyimpan basis datanya sendiri. Memasang aplikasi pada dua komputer tidak mengaktifkan sinkronisasi.

```mermaid
flowchart TD
  A[Windows · C# dan WinUI 3] --> B[DLL dan antarmuka C]
  C[macOS · SwiftUI dan AppKit] --> D[UniFFI]
  E[Linux · GTK 4] --> F[Inti Rust]
  G[CLI dan server MCP] --> F
  H[Konektor opsional] --> G
  B --> F
  D --> F
  F --> I[(SQLite)]
  F --> J[Lampiran lokal]
  F --> K[Ekspor dan cadangan]
```

## Jalur perubahan

Saat kartu berpindah, antarmuka meminta inti memvalidasi kolom tujuan. Inti menyimpan posisi serta perubahan di basis data. Riwayat mencatat pelaku. Aplikasi memeriksa perubahan dari proses lain sehingga tindakan CLI dan agen juga muncul di papan. Sebuah klaim agen mencegah dua sesi mengambil tugas yang sama. Pengatur waktu aktif didahulukan bila beberapa entri dimulai pada milidetik yang sama.

| Lokasi | Tanggung jawab |
|---|---|
| `core/src/store.rs`, `db.rs` | Operasi proyek dan tugas, transaksi, migrasi serta akses SQLite |
| `core/src/transfer.rs`, `attachments.rs` | Validasi impor, ekspor, jalur berkas dan cadangan |
| `core/src/agent.rs`, `connector/` | CLI, MCP, penjadwalan dan izin konektor |
| `windows/src/Deskcabin.Core` | Model C#, pertukaran data dengan DLL, pengaturan dan sumber bahasa |
| `windows/src/Deskcabin.App` | Jendela WinUI, halaman, editor tema dan interaksi |
| `mac/Sources/Deskcabin`, `mac/Resources` | Tampilan SwiftUI, lapisan AppKit dan lokalisasi |
| `linux/src` | Tampilan GTK, pemilih tema, lokalisasi dan animasi |
| `site` | Situs statis, identitas visual dan galeri |
| `samples/connector` | Contoh otomatisasi berbasis Python |

## Persiapan

Pasang Git dan Rust stabil minimal 1.91. Gunakan versi terkini yang sesuai dengan dependensi terkunci. Jalankan dari akar repositori.

```bash
git clone https://github.com/hairift/Deskcabin.git
cd Deskcabin
cargo test --manifest-path core/Cargo.toml --locked --no-default-features
```

### Windows

Gunakan Developer PowerShell, Visual Studio Build Tools dengan C++, Windows SDK serta .NET 8 SDK. Jalankan perintah .NET dari folder Windows agar versi SDK mengikuti `global.json`.

```powershell
cargo build --manifest-path core/Cargo.toml --release --locked --no-default-features --lib --bin deskcabin --bin deskcabin-thin
Set-Location windows
dotnet test tests/Deskcabin.Core.Tests -c Release
dotnet publish src/Deskcabin.App -c Release -r win-x64 -p:Platform=x64 -o ../dist/Deskcabin-windows-x64
& ../dist/Deskcabin-windows-x64/Deskcabin.exe
```

Untuk ARM64, pasang target Rust `aarch64-pc-windows-msvc` dan alat C++ ARM64. Gunakan target yang sama saat membangun DLL dan CLI. Sesuaikan `CoreLibraryDir` saat menerbitkan `win-arm64` seperti di [alur rilis](../.github/workflows/release.yml).

### macOS

Gunakan macOS 15+, Xcode dengan Swift 6.2 atau lebih baru dan Rust. Skrip menghasilkan binding UniFFI lalu memasang aplikasi di `~/Applications`. Simpan salinan aplikasi sebelumnya jika perlu.

```bash
cargo test --manifest-path core/Cargo.toml --locked
./mac/build.sh
VERSION=1.0.0 SIGN_IDENTITY=- ./mac/build.sh --dmg
```

Build biasa mengaktifkan alat uji. Opsi `--dmg` menghilangkannya dari aplikasi distribusi. Lihat [uji seret kartu](../mac/tools/drag-release.md).

### Linux

Pada Ubuntu 24.04 dengan Rust terpasang, siapkan GTK 4 dan alat kompilasi.

```bash
sudo apt-get install build-essential pkg-config libgtk-4-dev
cargo test --manifest-path linux/Cargo.toml --locked
cargo build --manifest-path linux/Cargo.toml --locked --release
./linux/target/release/deskcabin
```

Untuk pemasangan lokal jalankan `./linux/install.sh`. Letakkan `~/.local/bin` di PATH bila terminal belum menemukan program.

## Tahap pengembangan

1. **Reproduksi.** Catat versi sistem, arsitektur, bahasa dan langkah yang memicu masalah. Gunakan penyimpanan sementara. Hindari menyertakan basis data pribadi.
2. **Perubahan.** Gunakan istilah Indonesia untuk fungsi internal, variabel dan komentar baru bila sesuai. Pertahankan nama API, opsi CLI, skema JSON, kunci lokalisasi dan simbol FFI yang telah digunakan oleh klien.
3. **Validasi.** Tambahkan uji regresi. Periksa lintas tema, bahasa, skala tampilan, navigasi papan ketik dan preferensi pengurangan gerakan. Uji impor pada salinan dengan memeriksa jumlah proyek, tugas serta lampiran.
4. **Peninjauan.** Sertakan tujuan, dampak terhadap migrasi, hasil uji dan tangkapan layar. Jelaskan platform yang belum diuji.
5. **Rilis.** Selaraskan versi Cargo, skrip aplikasi, situs dan catatan rilis. Jalankan alur manual untuk menguji paket. Tag versi mengaktifkan pembuatan ulang paket dan publikasi setelah semua pekerjaan lulus.

## Hak cipta

Deskcabin © 2026 Muhammad Arif Triyana. Distribusi Deskcabin memakai [GNU GPL versi 3](../LICENSE). Pertahankan [pemberitahuan hak cipta](../HAK-CIPTA.txt) serta [pemberitahuan MIT komponen yang diadaptasi](../MIT.txt). Saat mendistribusikan versi modifikasi, tandai perubahan dan tanggalnya, sertakan lisensi dan sediakan kode sumber yang sesuai menurut GPLv3. Lisensi font dan ikon pihak ketiga tetap berlaku.

## Uji alur CLI dan MCP

Setelah membangun CLI, jalankan perintah berikut dari akar repositori dengan Python 3.9+. Di Windows gunakan `python` dan tambahkan `.exe` ke jalur CLI.

```bash
python3 pengujian/alur.py core/target/release/deskcabin
```

Skrip membuat direktori sementara dengan basis data kosong. Skrip memeriksa label, hambatan, laporan progres, lampiran, ekspor, arsip, pemulihan, negosiasi MCP dan pembacaan tugas oleh agen. Direktori sementara dibersihkan setelah uji. Hindari opsi Python `-O` karena menonaktifkan pemeriksaan hasil.
