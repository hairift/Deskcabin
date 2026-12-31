# Kotak masuk dari berkas

Contoh untuk Python 3 ini mengubah setiap baris berisi teks menjadi satu judul tugas. Gunakan berkas khusus. **Konektor mengosongkan berkas setelah impor berhasil.** Semua tugas masuk dalam satu transaksi. Izin yang diminta adalah `read` dan `write-tasks`.

Buat dahulu proyek berkunci WEB. Jalankan contoh ini di Bash dari akar repositori.

```bash
berkas=$(mktemp)
deskcabin connector add samples/connector/inbox --yes
deskcabin connector set inbox file "$berkas"
deskcabin connector set inbox project WEB
deskcabin connector run inbox --check
printf '%s\n' 'Periksa formulir kontak' 'Tulis panduan pengguna' >> "$berkas"
deskcabin connector run inbox
deskcabin tasks WEB
```

Kolom tujuan bawaan adalah `To Do`. Pilih kolom lain dengan `deskcabin connector set inbox lane "In Progress"`. Aktifkan pemrosesan tiap menit dengan `deskcabin connector enable inbox`. Hentikan dengan `deskcabin connector disable inbox`. Periksa riwayat beraktor `inbox` atau jalankan `deskcabin connector log inbox`.

Kembali ke [panduan konektor](../../../CONNECTORS.md).
