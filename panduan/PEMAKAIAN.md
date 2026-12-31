# Panduan pemakaian sehari-hari

## Membagi pekerjaan

Gunakan **proyek** untuk memisahkan ruang kerja, **modul** untuk hasil yang ingin dicapai, dan **label** untuk ciri yang bisa dimiliki banyak tugas. Sebuah tugas dapat memiliki satu modul dan beberapa label.

Misalnya, sebuah situs studio sedang disiapkan untuk diluncurkan. Buat proyek berkunci `WEB`, modul **Peluncuran**, lalu label **Konten** dan **Desain**. Tugas menulis profil serta memilih foto berada dalam modul yang sama, dengan label yang berbeda. Menyaring berdasarkan modul menunjukkan apa saja yang belum selesai untuk peluncuran. Menyaring berdasarkan label memperlihatkan beban kerja per jenis pekerjaan.

### Fungsi kolom

| Status | Kapan dipakai |
|---|---|
| `backlog` | Ide yang belum dipilih untuk dikerjakan |
| `todo` | Tugas siap dimulai |
| `doing` | Pekerjaan sedang berlangsung, termasuk kolom peninjauan jika diatur demikian |
| `done` | Tugas selesai dan pengatur waktu berhenti |

Nama kolom dan arti statusnya dapat berbeda. Dua kolom **Draf** dan **Tinjau** dapat sama-sama memakai status `doing`. Jika hanya ingin memindahkan kartu ke salah satunya melalui terminal, tulis nama kolom yang tepat, misalnya `deskcabin move WEB-1 "Tinjau"`.

## Pintasan

Pilih sebuah kartu sebelum memindah atau menyelesaikan tugas. Ketika fokus berada di editor teks, tutup editor terlebih dahulu jika pintasan ditangani oleh editor.

| Tindakan | Windows | Linux | macOS |
|---|---|---|---|
| Buat tugas | Ctrl+N | Ctrl+N | ⌘N |
| Buat proyek | Ctrl+Shift+N | Ctrl+Shift+N | ⇧⌘N |
| Beranda | Ctrl+0 | Ctrl+0 | ⌘0 |
| Cari dan jalankan perintah | Ctrl+K | Ctrl+K | ⌘K |
| Tampilkan atau sembunyikan navigasi | Ctrl+S | Ctrl+S | ⌘S |
| Ringkasan, papan, modul, label | Ctrl+1 hingga 4 | Pilih tab | ⌘1 hingga 4 |
| Ganti proyek menurut urutan | Alt+1 hingga 9 | Alt+1 hingga 9 | ⌃1 hingga 9 |
| Kolom sebelumnya atau berikutnya | Ctrl+[ atau Ctrl+] | Ctrl+[ atau Ctrl+] | ⌘[ atau ⌘] |
| Selesaikan tugas | Ctrl+Enter | Ctrl+Enter | ⌘Return |
| Ekspor semua | Ctrl+Shift+E | Ctrl+Shift+E | ⇧⌘E |
| Impor | Ctrl+Shift+I | Ctrl+Shift+I | ⇧⌘I |

## Catatan dan hubungan

Gunakan Markdown untuk memecah tugas menjadi langkah-langkah kecil. Buat tugas terpisah jika langkah membutuhkan tenggat, waktu atau riwayat sendiri.

```markdown
## Sebelum terbit

- [x] Pilih foto studio
- [ ] Periksa ejaan
- [ ] Minta persetujuan pemilik

**Ukuran gambar** maksimal 1 MB untuk halaman depan.
```

Jika penerbitan WEB-2 harus menunggu WEB-1, hubungkan keduanya. Jenis `blocks` menyatakan ketergantungan, `relates` menyatakan kaitan tanpa hambatan, dan `evidence` menyimpan bukti berupa alamat atau jalur.

```bash
deskcabin link WEB-1 blocks WEB-2
deskcabin tasks WEB --blocked
deskcabin ringkasan WEB
deskcabin done WEB-1
deskcabin next WEB
```

Perintah `next` memilih tugas siap dikerjakan menurut prioritas, tenggat, lalu posisi. Tugas yang masih terhambat dilewati. Perintah `ringkasan` menghitung semua tugas yang sesuai filter, termasuk tugas selesai. Persentase dibulatkan ke bawah. Proyek kosong menampilkan 0%. Daftar prioritas memuat tugas terbuka dengan prioritas tinggi atau mendesak yang tidak terhambat.

## Mengaitkan perubahan Git

Hubungkan folder repositori yang berisi riwayat Git. Ganti jalur dan ID contoh di bawah sesuai komputer Anda.

```bash
deskcabin repository WEB /home/anda/studio
deskcabin edit WEB-1 --commit-id abc1234
deskcabin show WEB-1
```

Gunakan `deskcabin edit WEB-1 --no-commit-id` untuk melepas hubungan. Hash dan waktu yang sudah ditemukan tetap tersimpan saat repositori tidak tersedia. Setelah mengimpor ke komputer lain, hubungkan kembali jalur lokal sebelum memasukkan commit baru.

## Pemulihan dan kendala umum

| Gejala | Pemeriksaan |
|---|---|
| Terminal tidak mengenali perintah | Gunakan jalur lengkap. Di Windows pastikan Anda menjalankan `bin\deskcabin.exe`. Buka terminal baru setelah PATH berubah. |
| Basis data tidak ditemukan | Buka aplikasi sekali. Periksa lokasi berkas serta nilai `DESKCABIN_STORE`. Pada WSL, panggil CLI Windows bila ingin memakai data Windows. |
| Arsip kosong atau tugas hilang dari papan | Periksa proyek aktif, filter, lingkup modul, kolom selesai dan daftar arsip. Jalankan `deskcabin tasks WEB --all` lalu `deskcabin tasks WEB --archived`. |
| Lampiran tidak ada setelah pindah komputer | Periksa folder `attachments/` di samping ekspor atau cadangan. Gunakan `deskcabin attachments WEB-1` dan lihat nilai `exists`. |
| ID commit tidak dikenali | Periksa repositori aktif dan pastikan commit tersedia di salinan lokal. Coba hash lengkap jika awalan cocok dengan lebih dari satu commit. |
| Tema tidak menampilkan animasi | Periksa preferensi pengurangan gerakan sistem. Mengubah warna proyek saja berbeda dari berpindah mode terang dan gelap. |
| Windows gagal menemukan DLL | Ekstrak ulang seluruh ZIP sesuai arsitektur. Hindari menyalin satu berkas EXE saja. |
| macOS menolak aplikasi | Periksa versi macOS, arsitektur, asal unduhan dan checksum. Paket bertanda tangan ad hoc dapat memicu Gatekeeper. Alternatifnya, bangun dari kode sumber. |
| Linux tidak membuka jendela | Jalankan `deskcabin` tanpa argumen dari terminal dalam sesi grafis. Periksa ketersediaan GTK 4.12 atau yang lebih baru. |
| Konektor berhenti | Periksa jadwal dan log lewat `deskcabin connector log ID`. Jeda konektor sebelum memperbaiki konfigurasi. |

Sebelum mengirim laporan masalah, samarkan informasi pribadi dalam gambar dan log. Sertakan sistem operasi, arsitektur, versi aplikasi, langkah reproduksi, hasil yang diharapkan dan hasil yang terlihat.
