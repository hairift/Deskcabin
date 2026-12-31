# Contoh sinkronisasi S3

Contoh Python 3.9+ ini bertukar perubahan melalui penyimpanan yang kompatibel dengan S3. Gunakan data uji dan ruang penyimpanan terpisah. Kode ini merupakan contoh pengembangan yang belum diaudit untuk data sensitif. Pertahankan cadangan lokal beserta lampirannya.

## Menyiapkan perangkat

1. Siapkan bucket privat dan kredensial terbatas pada lokasi yang digunakan. Tentukan alamat layanan HTTPS, wilayah, nama bucket, dan prefiks yang sama untuk semua perangkat.
2. Periksa program dan izinnya. Jalankan `deskcabin connector add samples/connector/s3 --yes` dari akar repositori.
3. Atur `endpoint`, `region`, `bucket` dan `prefix` dengan `deskcabin connector set s3 NAMA NILAI`. Prefiks awal adalah `deskcabin/`.
4. Masukkan `access_key`, `secret_key`, serta `passphrase` lewat pengaturan atau stdin. Gunakan frasa sandi yang sama pada semua perangkat dan simpan salinannya secara aman. Frasa yang hilang tidak dapat dipulihkan oleh aplikasi.
5. Jalankan `deskcabin connector run s3 --check`. Jika berhasil, jalankan `deskcabin connector run s3` pada perangkat pertama sebelum menghubungkan perangkat kedua. Periksa `deskcabin connector log s3`.
6. Aktifkan jadwal satu menit dengan `deskcabin connector enable s3`. Bila aplikasi ditutup, penjadwal dapat dijalankan lewat `deskcabin connector serve`.

## Perubahan bersamaan

Perangkat mengirim keadaan awal dan kemudian hanya perubahan baru. Setiap perangkat menyimpan posisi baca. Saat dua perangkat mengubah bidang yang sama, nilai terbaru menang dan riwayat menyimpan perubahan sebelumnya. Mengganti alamat, bucket, prefiks atau frasa sandi memulai pencatatan posisi baru. Bila aplikasi meminta keputusan setelah pemulihan, tinjau data lokal dan salinan bersama sebelum memilih kirim atau buang.

## Pengujian terisolasi

Dari akar repositori, jalankan `(cd core && cargo build) && python3 samples/connector/s3/test.py` di Bash. Pengujian menggunakan layanan lokal tiruan. Tidak perlu memasukkan kredensial layanan nyata.

Kembali ke [panduan konektor](../../../CONNECTORS.md).
