# Deskcabin 1.2.0

Versi ini memperbarui tampilan papan, bilah sisi, dan perpindahan antara mode terang dan gelap. Data proyek tetap berada di komputer Anda.

## Perubahan tampilan

- Bilah sisi dan kolom macOS mengikuti mode tampilan dengan kontras yang lebih lembut.
- Pilihan tema bawaan kini terdiri dari Laguna dan Senja. Ilustrasi karakter dan tema merah telah dihapus. Warna proyek lama tetap tersimpan sebagai warna kustom.
- Peralihan tampilan Windows memakai sapuan tinta dari kanan atas selama 1,5 detik. Pengaturan pengurangan gerakan tetap berlaku.
- Situs kembali menampilkan maskot di bagian pembuka. Galeri di bawahnya memuat tangkapan layar dan [video transisi Windows](https://hairift.github.io/Deskcabin/galeri/tinta.mp4).

## Memperbarui dari versi sebelumnya

Ekspor data beserta lampiran, tutup aplikasi, lalu pasang paket baru. Di Windows ekstrak ke folder baru agar DLL lama tidak tertinggal. Jika proyek lama masih memakai warna sebelumnya, buka editor tema proyek dan pilih kembali palet yang Anda inginkan.

## Pilih berkas sesuai komputer

| Sistem | Paket | Cara membuka |
|---|---|---|
| Windows 10 versi 2004 ke atas atau Windows 11, Intel/AMD | [ZIP x64](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/Deskcabin-windows-x64.zip) | Ekstrak seluruh isi dan jalankan `Deskcabin.exe`. |
| Windows dengan prosesor ARM64 | [ZIP ARM64](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/Deskcabin-windows-arm64.zip) | Ekstrak seluruh isi dan jalankan `Deskcabin.exe`. |
| macOS 15 atau lebih baru, Apple Silicon | [DMG](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/Deskcabin.dmg) | Buka DMG lalu seret Deskcabin ke Applications. |
| Linux x86_64 dengan GTK 4.12+, disarankan Ubuntu 24.04 | [TAR.GZ](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/Deskcabin-linux-x86_64.tar.gz) | Ekstrak lalu jalankan `cd Deskcabin && ./install.sh` tanpa sudo. |

**Source code** berisi sumber untuk pengembang. Jika hanya ingin memakai aplikasi, pilih salah satu paket di atas.

## Fitur aplikasi

- **Ruang kerja pribadi.** Papan Kanban dan daftar, modul, prioritas, tenggat, label, pencarian lintas proyek serta arsip.
- **Catatan pekerjaan.** Tautkan tugas, tulis catatan Markdown, lampirkan berkas hingga 100 MB per berkas, catat waktu dan telusuri riwayat perubahan.
- **Tampilan.** Pilih bahasa Indonesia, sesuaikan warna proyek dengan Laguna atau Senja, dan lihat transisi tinta saat berganti mode tampilan.
- **Laporan singkat.** Jalankan `deskcabin ringkasan WEB` untuk melihat progres, tugas terhambat dan prioritas proyek. Ganti WEB dengan kunci proyek Anda.
- **Integrasi.** Gunakan Git, perintah `deskcabin`, server MCP dan konektor opsional. Cakupan antarmuka bervariasi menurut platform.
- **Data.** Ekspor JSON per proyek atau seluruh basis data. Simpan folder lampiran bersama cadangan. Saat mengimpor, pilih penggabungan untuk mempertahankan data lain.

## Konektor opsional

[Unduh paket konektor](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/Deskcabin-konektor.zip) untuk mengimpor baris berkas sebagai tugas atau mencoba sinkronisasi S3. Baca CONNECTORS.md sebelum mengaktifkan contoh. Keduanya membutuhkan Python 3.9+ dan CLI Deskcabin.

## Verifikasi dan batasan

Unduh [SHA256SUMS.txt](https://github.com/hairift/Deskcabin/releases/download/v1.2.0/SHA256SUMS.txt) bersama paket. Cocokkan nilai berkas dengan keluaran `Get-FileHash .\Deskcabin-windows-x64.zip` di PowerShell, `shasum -a 256 Deskcabin.dmg` di macOS atau `sha256sum Deskcabin-linux-x86_64.tar.gz` di Linux.

Paket Windows belum ditandatangani dengan sertifikat penerbit. Paket macOS memakai tanda tangan ad hoc dan belum dinotarisasi Apple. Sistem bisa menampilkan peringatan saat aplikasi dibuka. Periksa asal berkas dan checksum. Hentikan instalasi jika hasilnya berbeda. Build otomatis tidak mencakup semua interaksi pada perangkat fisik.

[Mulai menggunakan Deskcabin](https://github.com/hairift/Deskcabin#readme) · [Cakupan 150 fitur](https://github.com/hairift/Deskcabin/blob/main/panduan/FITUR.md) · [Laporkan masalah](https://github.com/hairift/Deskcabin/issues) · [Lisensi GPLv3](https://github.com/hairift/Deskcabin/blob/main/LICENSE)
