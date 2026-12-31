# Uji regresi saat kartu dilepas

Papan menangani gerakan seret karena baris kartu bisa menghilang saat papan bergulir otomatis di dekat tepi. Saat baris menangani gerakan itu sendiri, perpindahan penunjuk dan pelepasan tombol tetikus terkadang tidak sampai ke pengendali. Kartu serta celah tempat menyisipkannya tetap menggantung meskipun aplikasi masih merespons.

Pengujian dengan `APP_DRAG_RELEASE_TEST=1` menggunakan kolom panjang berisi data contoh dan mengirim peristiwa tetikus langsung ke jendela uji. Pengujian memastikan baris asal sudah didaur ulang, posisi penunjuk masih diperbarui, urutan penyisipan berubah, urutan akhir tersimpan, dan status seret dihapus. Pengujian juga mencakup perpindahan antarkolom, perpindahan dalam satu kolom, dan pembatalan.

Jalankan `mac/build.sh` tanpa opsi `--dmg` agar `TEST_TOOLS` tersedia, lalu jalankan perintah berikut.

```sh
APP_STORE="$(mktemp -d /tmp/deskcabin-drag-release.XXXXXX)/store.sqlite" \
APP_SEED=1 APP_SNAPSHOT=/tmp/deskcabin-drag-release-shots \
APP_DRAG_RELEASE_TEST=1 ~/Applications/Deskcabin.app/Contents/MacOS/Deskcabin
```

Pengujian mencetak diagnostik `RELEASE` dan `DROP`, lalu keluar. Pengujian ini tidak menjalankan seluruh rangkaian tangkapan layar atau mengganti tema terang dan gelap. Selalu gunakan direktori sementara agar data pribadi tetap aman.
