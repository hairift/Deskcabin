# Verifikasi Deskcabin

Bedakan keberadaan fitur dalam kode, kelulusan uji otomatis, dan pengalaman pengguna pada perangkat nyata. [Matriks fitur](FITUR.md) merangkum kemampuan setiap antarmuka. Halaman ini mencatat apa yang dijalankan secara langsung.

## Tampilan versi 1.2.0

[Pengujian macOS](https://github.com/hairift/Deskcabin/actions/runs/52886717092) memakai proyek contoh yang sama untuk mode [terang](../site/galeri/mac-terang.png) dan [gelap](../site/galeri/mac-gelap.png). Periksa latar bilah sisi, kolom dan kartu. Proyek yang disimpan dengan mode terang secara eksplisit tetap mempertahankan pilihan tersebut. Pilih kembali Laguna atau atur mode proyek ke otomatis agar mengikuti aplikasi.

[Pengujian Windows](https://github.com/hairift/Deskcabin/actions/runs/52886715867) merekam papan WinUI dari gelap ke terang. Saat alat pengujian aktif, jam animasi bergerak satu langkah setiap 1/30 detik. Aplikasi merender 46 bingkai dari 0 sampai 1,5 detik. [Video MP4](../site/galeri/tinta.mp4) menahan bingkai pertama selama 0,8 detik dan bingkai terakhir selama 1,2 detik agar kedua keadaan mudah dibandingkan. Video memperlihatkan hasil render dan pola tinta. Kecepatan perangkat, waktu persiapan transisi dan jeda pemuatan tidak diukur dalam rekaman ini.

Untuk mengulang perekaman, jalankan alur **Uji dan kemas Deskcabin** dari GitHub Actions. Unduh artefak Galeri, buka direktori light, lalu gabungkan hasil render dengan FFmpeg.

```bash
ffmpeg -framerate 30 -i tinta-%03d.png -vf "tpad=start_mode=clone:start=24:stop_mode=clone:stop=36" -c:v libx264 -pix_fmt yuv420p -crf 14 -movflags +faststart tinta.mp4
```

## Tampilan versi 1.1.0

- [Windows, Linux dan macOS](https://github.com/hairift/Deskcabin/actions/runs/52883354657). Ketiga pekerjaan kompilasi berhasil dan galeri Windows dijalankan pada basis data sementara. GitHub menolak tahap penerbitan dari cabang utama dengan HTTP 403. [Alur berdasarkan tag](https://github.com/hairift/Deskcabin/actions/runs/52884477461) menggunakan komit yang sama. Ketiga paket platform lulus tahap kompilasi, tetapi pembuatan rilis otomatis kembali ditolak. [Pengunggahan melalui draf](https://github.com/hairift/Deskcabin/actions/runs/52885576892) memverifikasi tag, komit, hasil uji dan isi kedua arsip Windows. Kelima unduhan [versi 1.1.0](https://github.com/hairift/Deskcabin/releases/tag/v1.1.0) merespons HTTP 200. Nilai SHA-256 yang dilaporkan GitHub sesuai dengan daftar rilis. Windows ARM64 melalui kompilasi dan pemeriksaan paket tanpa uji pada perangkat ARM64.
- [Papan macOS](https://github.com/hairift/Deskcabin/actions/runs/52883349945/job/163717224859). Penempatan antarkolom, di dalam kolom, pembatalan seret dan pemindahan antarkelompok menghasilkan selisih 0 poin antara posisi tujuan animasi dan posisi akhir kartu.
- [Papan Linux](https://github.com/hairift/Deskcabin/actions/runs/52883695293). Pengujian layar virtual memakai proyek Studio Pesisir dengan lima kartu dan satu tugas selesai. Laporan CLI harus menunjukkan kemajuan 20%.
- Situs diuji di Edge pada lebar 320 sampai 1440 piksel. Pemeriksaan mencakup pemilihan tema, pembesaran tangkapan layar, tombol Escape dan pengurangan gerakan.
- Rasio kontras teks utama terhadap latar dasar adalah 12,92:1 pada mode terang dan 12,70:1 pada mode gelap. Perhitungan ini menggunakan warna dasar tanpa efek transparansi. Hasilnya tidak mewakili setiap kombinasi warna kustom.

Tangkapan layar merekam keadaan akhir. Untuk memeriksa gerak tinta di desktop, ikuti langkah pengujian tampilan di bagian akhir.

## Riwayat pengujian versi 1.0.0

| Lingkungan | Pemeriksaan | Bukti |
|---|---|---|
| Windows x64 | 199 pengujian pustaka Rust dan 4 pengujian peluncur CLI. 235 pengujian C# terhadap DLL Rust | [Log Windows](https://github.com/hairift/Deskcabin/actions/runs/52877826623/job/163698914460) |
| Windows ARM64 | Kompilasi DLL dan CLI untuk ARM64, penerbitan aplikasi, pemeriksaan isi ZIP. Aplikasi belum dijalankan di perangkat ARM64 | [Alur rilis](https://github.com/hairift/Deskcabin/actions/runs/52877826623) |
| macOS 26 | 210 pengujian inti Rust dan 3 pengujian peluncur. Aplikasi SwiftUI dibangun, tanda tangan ad hoc diperiksa dan DMG dibuat | [Log macOS](https://github.com/hairift/Deskcabin/actions/runs/52877826623/job/163698914050) |
| Linux x86_64 | 49 pengujian GTK dan kompilasi versi rilis pada Ubuntu 24.04 | [Log Linux](https://github.com/hairift/Deskcabin/actions/runs/52877826623/job/163698914523) |
| Linux dalam layar virtual | Buat proyek dan lima tugas termasuk satu tugas selesai. Periksa laporan 20%, buka jendela GTK dan rekam papan | [Tangkapan Linux](../site/galeri/linux.png) |
| Windows dengan data contoh | Jalankan aplikasi dalam mode uji dan rekam sembilan tampilan dari jendela WinUI | [Pembuatan galeri](https://github.com/hairift/Deskcabin/actions/runs/52876649344) |
| CLI dan MCP | Buat tugas saling terkait, lepaskan hambatan, ekspor, arsipkan, pulihkan, baca lampiran lewat MCP dan periksa daftar 26 alat | [Skrip yang dapat diulang](../pengujian/alur.py) |

### Pemeriksaan interaksi macOS

[Uji antarmuka macOS](https://github.com/hairift/Deskcabin/actions/runs/52880104150/job/163706468150) merekam papan terang dan gelap, memeriksa menu “Hapus Label…” dengan klik kanan serta Control-klik, dan mengukur gulir vertikal. Posisi gulir bergerak dari 0 ke 764 poin lalu kembali ke 191 poin. Status seret berakhir setelah kartu dilepas.

Skenario pembatalan seret tidak menemukan kartu pada putaran terakhir. [Putaran sebelumnya](https://github.com/hairift/Deskcabin/actions/runs/52879449296/job/163704298036) merekam pembatalan dan perpindahan kartu dengan selisih posisi 0 poin, tetapi gagal pada pembacaan indeks kartu setelah gulir. Penguji kemudian memakai posisi gulir SwiftUI secara langsung agar pengukuran tidak bergantung pada kartu yang sudah didaur ulang.

### Konektor contoh

- **Kotak masuk.** Dua judul berisi tanda baca dan emoji masuk dengan karakter utuh. Berkas masukan kosong setelah transaksi berhasil.
- **S3.** Uji pada Windows menggunakan layanan lokal tiruan berhasil menyelesaikan 269 permintaan. Skenario mencakup impor awal 56 tugas, penyuntingan pada beberapa perangkat, pemulihan keadaan, pergantian folder dan pelaporan pengaturan yang salah. Ini menguji perilaku contoh dan tidak menilai keamanan layanan S3 atau menggantikan audit independen.
- **Paket terpisah.** Pembaruan penanganan UTF-8 dan kode keluar peluncur Windows tersedia di cabang utama dan paket konektor tambahan. Untuk contoh ini gunakan paket tambahan, karena arsip kode sumber otomatis tag v1.0.0 dibuat sebelum perbaikan tersebut.

Jalankan skrip dari [panduan pengembangan](PENGEMBANGAN.md). Skrip menggunakan data sementara. Integrasi eksternal seperti akun penyimpanan nyata tidak diperlukan untuk menguji alur lokal.

## Batas pengujian

- Gambar dibuat dengan data contoh. Nama proyek dan isi kartu tidak berasal dari data pengguna.
- Uji otomatis tidak memverifikasi satu per satu semua kombinasi bahasa, perangkat input, skala monitor dan tema. Nama kolom adalah data proyek yang dapat disunting, sehingga dapat tetap berbahasa Inggris setelah bahasa menu berubah.
- Pembuatan paket tidak membuktikan kompatibilitas dengan setiap distribusi Linux, setiap pembaruan Windows atau komputer Mac berbasis Intel.
- Sebelum memakai data penting, coba pemulihan di ruang sementara serta periksa isi catatan, jumlah tugas dan lampiran. Jangan berbagi cadangan asli melalui laporan masalah.

## Cara mengecek perubahan tampilan

1. Buat proyek tanpa data, periksa layar sambutan, kemudian buat kartu dengan judul panjang dan beberapa label.
2. Buka daftar dan papan. Ubah lebar jendela, buka panel detail dan pastikan kolom di luar layar dapat dicapai dengan menggulir mendatar.
3. Pilih Laguna dan Senja secara bergantian. Ubah mode terang dan gelap. Ulangi dengan pengurangan gerakan aktif.
4. Gunakan papan ketik untuk membuka pencarian, menyeleksi tugas, memindahkan tugas ke kolom berikutnya dan menandainya selesai.
5. Buka ulang aplikasi untuk memastikan preferensi dan data tersimpan. Bandingkan hasil dengan `deskcabin ringkasan KUNCI`.
