# Deskcabin 1.0.0

Rilis perdana Deskcabin karya Muhammad Arif Triyana. Kelola tugas pribadi di komputer sendiri tanpa perlu mendaftar akun. Aplikasi dapat dipakai tanpa koneksi internet. Konektor jaringan bersifat opsional.

## Pilih berkas sesuai komputer

| Sistem | Paket | Cara membuka |
|---|---|---|
| Windows 10 versi 2004 ke atas atau Windows 11, Intel/AMD | [ZIP x64](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin-windows-x64.zip) | Ekstrak seluruh isi dan jalankan `Deskcabin.exe`. |
| Windows dengan prosesor ARM64 | [ZIP ARM64](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin-windows-arm64.zip) | Ekstrak seluruh isi dan jalankan `Deskcabin.exe`. |
| macOS 15 atau lebih baru, Apple Silicon | [DMG](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin.dmg) | Buka DMG lalu seret Deskcabin ke Applications. |
| Linux x86_64 dengan GTK 4.12+, disarankan Ubuntu 24.04 | [TAR.GZ](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin-linux-x86_64.tar.gz) | Ekstrak lalu jalankan `cd Deskcabin && ./install.sh` tanpa sudo. |

**Source code** berisi sumber untuk pengembang. Jika hanya ingin memakai aplikasi, pilih salah satu paket di atas.

## Yang tersedia

- **Ruang kerja pribadi.** Papan Kanban dan daftar, modul, prioritas, tenggat, label, pencarian lintas proyek serta arsip.
- **Catatan pekerjaan.** Tautkan tugas, tulis catatan Markdown, lampirkan berkas hingga 100 MB per berkas, catat waktu dan telusuri riwayat perubahan.
- **Tampilan.** Pilih bahasa Indonesia, sesuaikan warna proyek dengan Laguna, Senja atau Jaring Merah, dan lihat transisi tinta saat berganti mode tampilan.
- **Laporan singkat.** Jalankan `deskcabin ringkasan WEB` untuk melihat progres, tugas terhambat dan prioritas proyek. Ganti WEB dengan kunci proyek Anda.
- **Integrasi.** Gunakan Git, perintah `deskcabin`, server MCP dan konektor opsional. Cakupan antarmuka bervariasi menurut platform.
- **Data.** Ekspor JSON per proyek atau seluruh basis data. Simpan folder lampiran bersama cadangan. Saat mengimpor, pilih penggabungan untuk mempertahankan data lain.

## Verifikasi dan batasan

Unduh [SHA256SUMS.txt](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/SHA256SUMS.txt) bersama paket. Cocokkan nilai berkas dengan keluaran `Get-FileHash .\Deskcabin-windows-x64.zip` di PowerShell, `shasum -a 256 Deskcabin.dmg` di macOS atau `sha256sum Deskcabin-linux-x86_64.tar.gz` di Linux.

Paket Windows belum ditandatangani dengan sertifikat penerbit. Paket macOS memakai tanda tangan ad hoc dan belum dinotarisasi Apple. Sistem bisa menampilkan peringatan saat aplikasi dibuka. Periksa asal berkas dan checksum. Hentikan instalasi jika hasilnya berbeda. Build otomatis tidak mencakup semua interaksi pada perangkat fisik.

[Mulai menggunakan Deskcabin](https://github.com/hairift/Deskcabin#readme) · [Cakupan 150 fitur](https://github.com/hairift/Deskcabin/blob/main/panduan/FITUR.md) · [Laporkan masalah](https://github.com/hairift/Deskcabin/issues) · [Lisensi GPLv3](https://github.com/hairift/Deskcabin/blob/main/LICENSE)

## Contoh konektor opsional

[Unduh Deskcabin-konektor.zip](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin-konektor.zip) untuk mengimpor baris berkas sebagai tugas atau mencoba sinkronisasi S3 dengan data uji. Paket ini memerlukan Python 3.9+ dan CLI Deskcabin. Ekstrak ZIP lalu baca **CONNECTORS.md** sebelum mengaktifkan konektor.

Paket tambahan dibuat dari [pembaruan b70c783](https://github.com/hairift/Deskcabin/commit/b70c783) setelah tag aplikasi. Gunakan versi ini untuk memperoleh perbaikan UTF-8 dan pelaporan galat di Windows. Kedua contoh terpisah dari aplikasi desktop dan tidak dijalankan otomatis. Uji S3 menggunakan server tiruan lokal.

SHA-256 khusus paket konektor adalah **69edd1c6cec3ae933c9d7704a2e53965a9d4518150fef2d5eab58704689af668**.
