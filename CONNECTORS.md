# Konektor Deskcabin

Konektor adalah program lokal yang dapat membaca pengaturan dan memanggil CLI. Aplikasi utama tidak memerlukan konektor untuk bekerja. Gunakan [Kotak masuk](samples/connector/inbox/README.md) untuk mencoba otomatisasi berkas atau lihat [contoh S3](samples/connector/s3/README.md) untuk pertukaran perubahan.

## Unduh contoh

Gunakan [paket konektor untuk versi 1.0.0](https://github.com/hairift/Deskcabin/releases/download/v1.0.0/Deskcabin-konektor.zip) atau folder `samples/connector` dari cabang utama. Ekstrak seluruh ZIP, lalu buka terminal di folder yang berisi `CONNECTORS.md`. Kedua contoh memerlukan Python 3.9 atau yang lebih baru serta CLI Deskcabin. Di Windows, gunakan paket ini untuk memperoleh perbaikan karakter Unicode dan pelaporan galat.

## Sebelum memasang

1. Baca `connector.json`, lalu periksa program yang ditunjuk oleh `run`. Konektor berjalan dengan hak akun pengguna. Izin API membatasi panggilan ke Deskcabin, tetapi tidak mengisolasi proses dari seluruh sistem.
2. Buka terminal dari akar kode sumber. Jalankan `deskcabin connector add samples/connector/inbox` untuk meninjau permintaan izin. Tambahkan `--yes` hanya setelah memeriksanya.
3. Atur bidang wajib melalui pengaturan atau `connector set`. Masukkan rahasia melalui stdin. Jangan memasukkan rahasia ke repositori, argumen terminal, atau berkas contoh.
4. Jalankan `deskcabin connector run inbox --check`, lalu coba sekali tanpa `--check`. Periksa `deskcabin connector log inbox` dan riwayat tugas sebelum mengaktifkan jadwal.

## Menulis konektor

Gunakan folder baru berisi manifes dan program. Contoh berikut menjalankan pembaca proyek sekali per jam.

```json
{
  "id": "laporan",
  "name": "Laporan proyek",
  "version": "1.0.0",
  "run": {"macos":"bin/laporan","linux":"bin/laporan","windows":"bin/laporan.cmd"},
  "mode":"schedule",
  "every":"1h",
  "permissions":["read"],
  "settings":[]
}
```

Tetapkan izin eksekusi pada program Unix. Gunakan jalur relatif di dalam folder. Program menerima konfigurasi JSON melalui stdin. Variabel `DESKCABIN` menunjuk ke CLI, `DESKCABIN_STORE` ke basis data aktif, dan `DESKCABIN_CONNECTOR` serta `DESKCABIN_ACTOR` mengidentifikasi konektor. Lihat [program kotak masuk](samples/connector/inbox/bin/inbox) untuk contoh masukan, keluaran dan penanganan galat.

| Kebutuhan | Perintah |
|---|---|
| Lihat status, izin dan jadwal | `deskcabin connector show inbox` |
| Atur jeda sepuluh menit | `deskcabin connector every inbox 10m` |
| Jeda tanpa menghapus pengaturan | `deskcabin connector disable inbox` |
| Jalankan penjadwal saat aplikasi ditutup | `deskcabin connector serve` |
| Lihat perubahan baru | `deskcabin changes --follow` |

## Konsistensi data

Gunakan `batch` untuk perubahan yang harus berhasil bersama. Simpan posisi terakhir dengan `connector-state` setelah operasi berhasil. Simpan pemetaan ID dengan `connect` agar percobaan ulang tidak membuat duplikat. Gunakan `changes --connector ID` untuk melanjutkan dari posisi tersimpan. Nilai posisi bersifat lokal dan tidak ikut diekspor.

Jika sinkronisasi berhenti, nonaktifkan jadwal, buat cadangan, lalu periksa log dan pengaturan. `connector reset ID --yes` menghapus konfigurasi, rahasia, jadwal dan posisi lokal. Gunakan hanya bila ingin mengonfigurasi ulang.
