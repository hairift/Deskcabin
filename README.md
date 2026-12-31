<p align="center"><img src="site/logo.png" width="108" alt="Logo Deskcabin"></p>
<h1 align="center">Deskcabin</h1>
<p align="center"><strong>Papan kerja pribadi untuk Windows, macOS dan Linux.</strong><br>Atur tugas, tenggat, catatan dan waktu kerja tanpa harus membuat akun.</p>
<p align="center">
  <a href="https://github.com/hairift/Deskcabin/releases/latest"><img alt="Versi 1.1.0" src="https://img.shields.io/badge/versi-1.1.0-285847?style=flat-square"></a>
  <img alt="Inti Rust" src="https://img.shields.io/badge/Rust-inti%20aplikasi-814d3c?style=flat-square&amp;logo=rust">
  <img alt="Data lokal SQLite" src="https://img.shields.io/badge/SQLite-data%20lokal-445856?style=flat-square&amp;logo=sqlite">
  <a href="LICENSE"><img alt="GPL versi 3" src="https://img.shields.io/badge/lisensi-GPLv3-454742?style=flat-square"></a>
</p>
<p align="center"><a href="https://hairift.github.io/Deskcabin/">Situs resmi</a> · <a href="https://github.com/hairift/Deskcabin/releases/latest">Unduh aplikasi</a> · <a href="panduan/FITUR.md">150 fitur menurut platform</a> · <a href="panduan/PENGEMBANGAN.md">Panduan pengembang</a></p>

![Papan proyek Studio Pesisir di Deskcabin](site/galeri/papan.png)

## Instalasi

<img src="site/maskot.png" width="142" align="right" alt="Maskot platipus Deskcabin menyambut Anda">

Pilih paket sesuai sistem dan jenis prosesor. Semua paket di bawah memuat aplikasi desktop dan alat baris perintah. Untuk membangun aplikasi sendiri, ikuti [panduan kompilasi](panduan/PENGEMBANGAN.md).

| Sistem | Unduhan | Langkah pemasangan |
|---|---|---|
| Windows 10 2004+ dan 11 | [Intel/AMD x64](https://github.com/hairift/Deskcabin/releases/latest/download/Deskcabin-windows-x64.zip) · [ARM64](https://github.com/hairift/Deskcabin/releases/latest/download/Deskcabin-windows-arm64.zip) | Ekstrak seluruh ZIP dan buka `Deskcabin.exe`. Biarkan DLL dan folder pendukung di tempatnya. |
| macOS 15+ | [Apple Silicon](https://github.com/hairift/Deskcabin/releases/latest/download/Deskcabin.dmg) | Buka DMG dan seret aplikasi ke Applications. |
| Linux x86_64 | [GTK 4.12+](https://github.com/hairift/Deskcabin/releases/latest/download/Deskcabin-linux-x86_64.tar.gz) | Ekstrak arsip, buka terminal di folder Deskcabin, lalu jalankan `./install.sh` tanpa sudo. |

Lihat [catatan rilis](RILIS.md) untuk memeriksa checksum dan status tanda tangan. Paket Windows membawa .NET dan Windows App SDK. Efek Mica membutuhkan Windows 11.

## Membuat proyek pertama

1. **Pilih bahasa.** Buka pengaturan umum dan pilih Bahasa Indonesia, atau ikuti bahasa sistem. Tersedia pula bahasa Inggris, Arab, Jerman, Spanyol, Prancis, Jepang, Korea, Portugis Brasil, Ukraina, Vietnam dan Mandarin sederhana. Windows juga menyediakan bahasa Polandia.
2. **Buat ruang kerja.** Misalnya, buat proyek **Studio Pesisir** dengan kunci `WEB`. Tugas pertama mendapat ID `WEB-1`. Gunakan ID itu saat merujuk pekerjaan di catatan atau terminal.
3. **Pisahkan pekerjaan.** Buat modul **Peluncuran** dan label **Konten**. Tambahkan tugas **Tulis profil studio**, pilih tenggat dan isi catatan dengan daftar centang.
4. **Mulai bekerja.** Pindahkan kartu ke kolom yang sedang dikerjakan. Gunakan pengatur waktu jika ingin merekam durasi. Memulai pencatatan lain menghentikan pengatur sebelumnya.
5. **Tinjau hasil.** Tandai tugas selesai, buka riwayat untuk melihat perubahan, lalu ekspor proyek. Arsipkan pekerjaan lama bila ingin menyembunyikannya tanpa kehilangan riwayat.

[Panduan penggunaan, pintasan dan pemecahan masalah](panduan/PEMAKAIAN.md)

## Galeri aplikasi

Tangkapan layar berikut direkam dari aplikasi dengan data contoh. Empat bagian pertama menampilkan Windows. Klik judul untuk membuka galeri atau lihat [hasil pengujian](panduan/VERIFIKASI.md).

<details>
<summary><strong>Papan Kanban dan daftar tugas</strong></summary>

![Papan Kanban](site/galeri/papan.png)
![Daftar menurut kolom](site/galeri/daftar.png)
</details>

<details>
<summary><strong>Beranda dan ringkasan proyek</strong></summary>

![Beranda](site/galeri/beranda.png)
![Kemajuan proyek](site/galeri/ringkasan.png)
</details>

<details>
<summary><strong>Detail tugas, modul dan label</strong></summary>

![Detail tugas beserta catatan](site/galeri/detail.png)
![Modul proyek](site/galeri/modul.png)
![Label proyek](site/galeri/label.png)
</details>

<details>
<summary><strong>Mode gelap, Senja dan Jaring Merah</strong></summary>

![Mode gelap](site/galeri/gelap.png)
![Tema Senja](site/galeri/senja.png)
![Tema Jaring Merah](site/galeri/jaring.png)
</details>

<details>
<summary><strong>Linux · Papan GTK dengan antarmuka Indonesia</strong></summary>

![Papan Studio Pesisir di Linux](site/galeri/linux.png)
</details>

<details>
<summary><strong>macOS · Tampilan terang dan gelap</strong></summary>

Menu menggunakan bahasa Indonesia. Judul kartu dan nama kolom mengikuti isi proyek contoh.

![Kanban terang di macOS](site/galeri/mac-terang.png)
![Kanban gelap di macOS](site/galeri/mac-gelap.png)
</details>

## Fitur utama

| Bidang | Yang bisa dilakukan |
|---|---|
| Proyek | Kelola beberapa proyek, tentukan kunci, ikon dan palet masing-masing. Kelompokkan pekerjaan lewat modul, label dan sematan. |
| Papan | Seret kartu antarkolom, ubah urutan, beralih ke daftar, saring menurut atribut dan atur informasi yang ditampilkan. |
| Tugas | Pilih jenis tugas, bug, fitur atau penyempurnaan. Atur salah satu dari lima prioritas, tenggat, catatan Markdown dan hubungan antartugas. |
| Pencarian | Temukan pekerjaan lintas proyek lewat ID, judul atau isi catatan. Gunakan Ctrl+K atau ⌘K di macOS. |
| ⏱Waktu | Catat durasi manual atau jalankan satu pengatur waktu. Lihat entri sebelumnya dan hapus catatan waktu yang keliru. |
| Berkas | Lampirkan salinan lokal hingga 100 MB per berkas. Ikutkan berkas saat mencadangkan agar dapat dipulihkan bersama tugas. |
| Git | Hubungkan direktori kerja lokal. Masukkan ID commit untuk mendapatkan hash lengkap dan waktu commit beserta zona waktunya. Jalur repositori tidak ikut diekspor. |
| Riwayat | Telusuri siapa yang mengubah tugas dan kapan. Pulihkan nilai lama sebagai perubahan baru, atau arsipkan tugas yang belum diperlukan. |
| Integrasi | Hubungkan klien MCP, kelola klaim agen dan jalankan konektor. Impor data Jira atau Linear dari CSV, atau GitHub dari JSON melalui CLI. |
| Data | Simpan data di SQLite, ekspor satu atau semua proyek dan gunakan cadangan untuk pemulihan. |

**Perbedaan platform.** macOS memiliki beberapa gaya beranda dan ringkasan. Windows menyediakan panduan proyek pertama serta pengaturan papan per proyek. Di Linux, beberapa operasi Git dan konektor memerlukan terminal. Lihat [matriks lengkap](panduan/FITUR.md) untuk memeriksa dukungan setiap fungsi.

## Tema dan transisi

Pilih mode sistem, terang atau gelap dalam pengaturan tampilan. Gunakan editor tema proyek untuk memilih palet dan menyesuaikan hingga tiga warna. Pilihan mode aplikasi dan warna proyek dapat diatur terpisah.

| Palet | Karakter | Warna dasar |
|---|---|---|
| Laguna | Hijau sage dengan aksen pinus pada latar putih hangat | `#DCE6DF` · `#89A99B` · `#315C50` |
| Senja | Tanah liat dan cokelat hangat, mengikuti mode aplikasi | `#ECE0D6` · `#C08C6B` · `#814D3C` |
| Jaring Merah | Merah bata dan arang dengan Miles Morales di bilah sisi | `#272631` · `#713C49` · `#B9535B` |

Untuk melihat Miles Morales, buka proyek, pilih Jaring Merah dan tampilkan bilah sisi. Jika ruang vertikal terbatas, perbesar tinggi jendela. Pada proyek dari versi sebelumnya, pilih kembali palet untuk menerapkan warna baru.

Saat mode berganti, sapuan tinta menyebar dari sudut kanan atas sekitar 1,5 detik. Pengaturan pengurangan gerakan sistem dapat menonaktifkan efek ini. Coba juga tombol tema di [situs Deskcabin](https://hairift.github.io/Deskcabin/).

## Terminal dan agen

Buka aplikasi setidaknya sekali agar basis data dibuat. Di Windows gunakan `bin\deskcabin.exe` atau tambahkan CLI ke PATH lewat pengaturan. Pengguna macOS dapat menjalankan `Contents/Helpers/deskcabin` di paket aplikasi. Di Linux, jalankan `deskcabin` dengan argumen untuk memilih mode terminal.

```bash
deskcabin projects
deskcabin tasks WEB
deskcabin ringkasan WEB
deskcabin next WEB
deskcabin show WEB-1
deskcabin time-log WEB-1 30m --note "Menyusun draf profil"
deskcabin history WEB-1
deskcabin export studio.json --project WEB
```

Perintah **`ringkasan`** menghitung persentase selesai, pekerjaan tersisa, tugas aktif, hambatan dan ID prioritas tinggi yang tidak terhambat. Tambahkan `--module Peluncuran` atau `--label Konten` untuk mempersempit laporan. Hasil JSON tidak memuat isi catatan tugas.

Untuk MCP, gunakan jalur absolut CLI sebagai program dan `mcp` sebagai argumen tunggal. Klien mendapat akses ke data lokal yang sama. Pilih klien tepercaya dan periksa izin sebelum mengaktifkan otomatisasi. Pekerjaan dapat diklaim oleh satu sesi agen dan dilepas saat selesai.

[Referensi CLI dan MCP](AGENTS.md) · [Panduan konektor](CONNECTORS.md) · [Kotak masuk dari berkas](samples/connector/inbox/README.md) · [Contoh S3](samples/connector/s3/README.md)

## Cadangan dan pemulihan

| Platform | Basis data bawaan |
|---|---|
| Windows | `%APPDATA%\Deskcabin\Deskcabin.sqlite` |
| macOS | `~/Library/Application Support/Deskcabin/Deskcabin.sqlite` |
| Linux | `$XDG_DATA_HOME/Deskcabin/Deskcabin.sqlite` atau `~/.local/share/Deskcabin/Deskcabin.sqlite` |

1. Sebelum memperbarui atau berpindah komputer, ekspor seluruh data dan salin folder `attachments/` bersama hasil ekspor. Simpan satu salinan di lokasi terpisah.
2. Untuk membuka data di perangkat lain, pilih impor. Mode **Gabung** memperbarui entri dengan ID yang sama. Mode **Ganti semua** menghapus isi sebelumnya sebelum memasukkan data hasil ekspor.
3. Periksa jumlah proyek, buka beberapa tugas dan coba akses lampiran. Hubungkan ulang repositori Git lokal jika jalurnya berubah. Simpan cadangan sampai hasil pemulihan diperiksa.

## Pengembangan dan lisensi

Inti Rust melayani antarmuka C# dan WinUI 3 di Windows, SwiftUI dan AppKit di macOS, serta Rust dan GTK 4 di Linux. [Panduan pengembangan](panduan/PENGEMBANGAN.md) memuat diagram arsitektur, cara membangun setiap aplikasi, pengujian dan tahapan kontribusi. Sertakan versi aplikasi, sistem operasi serta langkah reproduksi saat [melaporkan masalah](https://github.com/hairift/Deskcabin/issues).

**Deskcabin © 2026 Muhammad Arif Triyana.** Anda dapat mempelajari, memodifikasi dan mendistribusikan Deskcabin sesuai [GNU GPL versi 3](LICENSE). Sertakan nama pencipta melalui [pemberitahuan hak cipta](HAK-CIPTA.txt), pertahankan [pemberitahuan komponen MIT](MIT.txt), tandai perubahan dan sediakan kode sumber yang sesuai ketika mendistribusikan versi turunan.

Ilustrasi Miles Morales dalam tema Jaring Merah dan tangkapan layarnya dikecualikan dari lisensi kode. Izin distribusi ilustrasi belum diverifikasi. Lihat [keterangan aset](HAK-CIPTA.txt).
