# Mengelola tugas Deskcabin

Gunakan CLI atau server MCP untuk bekerja pada basis data lokal yang sama dengan aplikasi.
Periksa proyek dengan `deskcabin projects`, lalu baca tugas dengan `show` sebelum menyunting.
WEB adalah kunci proyek, WEB-12 adalah nomor tugas. Nama label dan modul harus sudah ada.
Status dasar adalah `backlog`, `todo`, `doing` dan `done`. Tanggal memakai format YYYY-MM-DD.
Prioritas dapat berupa `none`, `low`, `medium`, `high` atau `urgent`. Jenis tugas dapat berupa
`task`, `bug`, `feature` atau `improvement`. Catatan mendukung Markdown dan daftar centang.

## Referensi perintah

Keluaran data menggunakan JSON. Jika terjadi galat, baca stderr dan periksa kode keluar.
Tanda kurung siku menandai opsi. Ganti WEB dan WEB-12 dengan kunci dan nomor Anda.

```text
deskcabin projects
deskcabin repository WEB /absolute/path/to/repo
deskcabin tasks WEB [--status doing] [--label Bug] [--module Launch] [--blocked] [--parent WEB-1] [--all] [--archived]
[--agent claude] [--session working]
deskcabin next [WEB] [--label Bug] [--module Launch] top open To Do item by priority, due date, and position
deskcabin show WEB-12
deskcabin search "header bug" [--limit 20]
deskcabin add WEB "Title" [--notes …] [--status todo] [--priority high] [--type bug]
[--commit-id abc1234]
[--due 2026-12-01] [--label Bug] [--label Design] [--module Launch] [--parent WEB-1] [--top]
deskcabin label-add WEB "Perf" [--color orange]
deskcabin module-add WEB "Checkout" [--description …] create a module in a project
deskcabin label-edit WEB Bug [--name …] [--color …] rename or recolor a label
deskcabin module-edit WEB Launch [--name …] [--description …]
deskcabin project-add "Mobile App" [--key APP] [--icon …] [--color teal]
deskcabin project-edit WEB [--name …] [--key …] [--icon …] [--color …] [--notes …]
deskcabin lane-add WEB Review --status doing [--index N]
deskcabin lane-edit WEB Review [--name …] [--status …] [--index N]
deskcabin edit WEB-12 [--title …] [--notes …] [--append-notes …] [--status doing]
[--priority …] [--type …] [--due 2026-12-01 | --no-due]
[--commit-id abc1234 | --no-commit-id]
[--label …]… [--add-label …] [--remove-label …] [--module … | --no-module]
[--parent WEB-1 | --no-parent]
[--agent-session blocked | working --agent claude --claim KEY]
deskcabin claim WEB-12 --agent claude [--force]
deskcabin release WEB-12 [--agent claude --claim KEY]
deskcabin move WEB-12 "In Progress"
deskcabin done WEB-12
deskcabin time WEB-12
deskcabin time-log WEB-12 30m [--note …]
deskcabin time-start WEB-12 [--note …]
deskcabin time-stop WEB-12
deskcabin time-delete WEB-12 <entry-id>
deskcabin archive WEB-12
deskcabin restore WEB-12
deskcabin history WEB-12 [--actor codex]
deskcabin history WEB [--actor codex]
deskcabin restore-change t12
deskcabin link WEB-12 blocks WEB-15
deskcabin unlink WEB-12 <link-id>
deskcabin attach WEB-12 /path/to/file [--name …]
deskcabin attachments WEB-12
deskcabin detach WEB-12 <attachment-id>
deskcabin connect WEB-12 github "o/r#24" [--url …]
deskcabin connections [WEB-12] [--connector github] [--outside-id "o/r#24"]
deskcabin connect-state WEB-12 github '{"title":"…"}'
deskcabin disconnect WEB-12 github
deskcabin delete WEB-12 --yes
deskcabin export [FILE] [--project WEB]
deskcabin import FILE [--replace --yes]
deskcabin import-file WEB export.csv
deskcabin changes [--since SEQ] [--follow] [--skip-device ID] [--connector NAME]
deskcabin connector-state github [--position SEQ] [--set KEY=VALUE]… [--unset KEY]… [--clear]
deskcabin apply < CHANGES
deskcabin discard-changes --after SEQ
deskcabin batch < CALLS
deskcabin connector list | show ID
deskcabin connector add FOLDER [--yes]
deskcabin connector set ID KEY [VALUE] [--project P] [--unset]
deskcabin connector enable|disable ID [--project P] turn it, or its work for a project, on or off
deskcabin connector every ID 10m|"0 9 * * 1-5"|default
deskcabin connector run ID [--check | --options NAME | --action ID [--input PATH]]
deskcabin connector log ID | remove ID --yes
deskcabin connector reset ID --yes
deskcabin connector serve
deskcabin mcp
```

## Kerja bersama agen

Daftarkan server dengan `claude mcp add deskcabin -- deskcabin mcp` atau atur klien lain agar
menjalankan `deskcabin` dengan argumen `mcp` melalui stdin/stdout. Panggil `tools/list` untuk skema
parameter. Alat menggunakan snake_case, misalnya `list_projects`, `next_task`, `get_task`, `update_task`.
Gunakan `claim_task` dengan nama agen sebelum mulai. Simpan nilai rahasia `claim` hanya selama sesi.
Jika tugas sudah diambil, pilih tugas lain. Tandai `agent_session` sebagai `blocked` saat terhambat
dan `working` saat melanjutkan. Status `done` mengakhiri klaim. Gunakan `release_task` untuk
melepasnya lebih awal. Pengambilalihan paksa memerlukan persetujuan pemilik tugas.
Gunakan `--append-notes` untuk menambah paragraf tanpa menimpa catatan dan `--add-label`
untuk mempertahankan label lama. CLI mencatat DESKCABIN_ACTOR, sedangkan MCP mencatat nama klien.
Utamakan arsip. Penghapusan permanen hanya tersedia lewat CLI di antara kedua antarmuka ini.

## Transaksi dan konektor

`batch` membaca satu objek JSON per baris, misalnya
`{"tool":"get_task","args":{"id":"WEB-12"}}`. Rujuk ID hasil pertama dengan `$1.id`.
Jika satu panggilan gagal, transaksi dibatalkan. Gunakan `changes --follow` untuk mengikuti perubahan
dan `apply` untuk menerapkan aliran dari perangkat lain. Nilai terbaru per bidang menang.
Periksa izin kode konektor sebelum mengaktifkannya. Rahasia dimasukkan lewat stdin.
`connector serve` menjalankan konektor saat aplikasi ditutup. Jalankan satu penjadwal saja.

## Lokasi data

- macOS — `~/Library/Application Support/Deskcabin/Deskcabin.sqlite`
- Linux — `~/.local/share/Deskcabin/Deskcabin.sqlite`
- Windows — `%APPDATA%\Deskcabin\Deskcabin.sqlite`

Gunakan `--store <jalur>` atau DESKCABIN_STORE untuk berkas uji terpisah.
Simpan folder `attachments/` bersama ekspor. Batas tiap berkas 100 MB.
Impor biasa menggabungkan data dan memperbarui ID yang sama. Opsi `--replace --yes`
mengganti isi basis data. Buat cadangan sebelum menggunakannya.
