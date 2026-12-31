#!/bin/sh
# Instalasi untuk pengguna saat ini. Tidak membutuhkan akses root.
set -eu
cd "$(dirname "$0")"

if [ -x ./deskcabin ] && [ -f ./deskcabin.png ]; then
  binary=./deskcabin icon=./deskcabin.png lisensi=.
else
  if ! command -v cargo >/dev/null 2>&1; then
    echo "Pasang Rust stabil dari https://rustup.rs untuk membangun Deskcabin, lalu coba kembali." >&2
    exit 1
  fi
  if ! command -v pkg-config >/dev/null 2>&1 || ! pkg-config --atleast-version=4.12 gtk4; then
    echo "Berkas pengembangan GTK 4.12 diperlukan untuk membangun Deskcabin." >&2
    echo "Pasang libgtk-4-dev (Ubuntu/Debian), gtk4 (Arch), atau gtk4-devel (Fedora)." >&2
    exit 1
  fi
  cargo build --release --locked
  binary=target/release/deskcabin icon=../site/shared/icons/columns-dark.png lisensi=..
fi

bin="${XDG_BIN_HOME:-$HOME/.local/bin}"
data="${XDG_DATA_HOME:-$HOME/.local/share}"
id=io.github.hairift.Deskcabin

install -Dm755 "$binary" "$bin/deskcabin"
for nama in LICENSE MIT.txt HAK-CIPTA.txt; do
  install -Dm644 "$lisensi/$nama" "$data/licenses/Deskcabin/$nama"
done
if [ -f ./fonts/Inter-LICENSE.txt ]; then
  font=./fonts/Inter-LICENSE.txt
else
  font=./Inter-LICENSE.txt
fi
install -Dm644 "$font" "$data/licenses/Deskcabin/Inter-LICENSE.txt"
# Pertahankan pilihan ikon pengguna.
[ -f "$data/icons/hicolor/256x256/apps/$id.png" ] || install -Dm644 "$icon" "$data/icons/hicolor/256x256/apps/$id.png"
mkdir -p "$data/applications"
# Gunakan jalur lengkap untuk peluncur aplikasi.
cat > "$data/applications/$id.desktop" <<DESKTOP
[Desktop Entry]
Type=Application
Name=Deskcabin
Comment=Kelola proyek dan tugas secara lokal
Exec=$bin/deskcabin
Icon=$id
Categories=Office;ProjectManagement;
StartupWMClass=$id
DESKTOP

echo "Deskcabin terpasang di $bin/deskcabin"
