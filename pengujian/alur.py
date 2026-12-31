"""Uji CLI dan MCP pada data sementara. Jalankan dengan Python 3.9 atau lebih baru."""

import json
import os
from pathlib import Path
import subprocess
import sys
from tempfile import TemporaryDirectory


def uji(program: Path, direktori: Path) -> None:
    basis = direktori / "contoh.sqlite"
    basis.touch()
    lingkungan = {**os.environ, "DESKCABIN_STORE": str(basis)}

    def jalankan(*argumen: str, masukan: str = "") -> str:
        hasil = subprocess.run(
            [str(program), *argumen], input=masukan, capture_output=True,
            encoding="utf-8", env=lingkungan, timeout=30, cwd=direktori,
        )
        if hasil.returncode:
            raise RuntimeError(f"{argumen} gagal. {hasil.stderr}")
        return hasil.stdout

    def perintah(*argumen: str):
        return json.loads(jalankan(*argumen))

    perintah("project-add", "Studio Pesisir", "--key", "WEB")
    perintah("label-add", "WEB", "Konten")
    perintah("add", "WEB", "Tulis profil", "--status", "doing", "--priority", "high", "--label", "Konten")
    perintah("add", "WEB", "Terbitkan situs")
    perintah("link", "WEB-1", "blocks", "WEB-2")
    awal = perintah("ringkasan", "WEB")
    assert awal["prioritas_tanpa_hambatan"] == ["WEB-1"]
    assert awal["terhambat"] == ["WEB-2"]
    assert perintah("ringkasan", "WEB", "--label", "Konten")["total"] == 1
    perintah("done", "WEB-1")
    akhir = perintah("ringkasan", "WEB")
    assert akhir["persen_selesai"] == 50 and akhir["terhambat"] == []

    lampiran = direktori / "catatan.txt"
    lampiran.write_text("Sesi tinjauan", encoding="utf-8")
    perintah("attach", "WEB-2", str(lampiran))
    ekspor = direktori / "proyek.json"
    assert perintah("export", str(ekspor), "--project", "WEB")["tasks"] == 2
    perintah("archive", "WEB-2")
    assert perintah("ringkasan", "WEB")["total"] == 1
    perintah("restore", "WEB-2")
    assert perintah("ringkasan", "WEB") == akhir

    pesan = [
        {"id": 1, "method": "initialize", "params": {"clientInfo": {"name": "uji"}}},
        {"method": "notifications/initialized"},
        {"id": 2, "method": "tools/list"},
        {"id": 3, "method": "tools/call",
         "params": {"name": "get_task", "arguments": {"id": "WEB-2"}}},
    ]
    masukan = "".join(json.dumps({"jsonrpc": "2.0", **isi}) + "\n" for isi in pesan)
    jawaban = [json.loads(baris)["result"] for baris in jalankan("mcp", masukan=masukan).splitlines()]
    assert jawaban[0]["serverInfo"]["name"] == "deskcabin"
    assert any(alat["name"] == "get_task" for alat in jawaban[1]["tools"])
    tugas = json.loads(jawaban[2]["content"][0]["text"])
    assert tugas["title"] == "Terbitkan situs"
    assert tugas["attachments"][0]["exists"]
    print(f"Berhasil. Dua tugas, satu lampiran, progres 50%, {len(jawaban[1]['tools'])} alat MCP.")


if __name__ == "__main__":
    if len(sys.argv) != 2 or not __debug__:
        sys.exit("Gunakan python pengujian/alur.py JALUR_CLI tanpa opsi -O.")
    with TemporaryDirectory(prefix="deskcabin-uji-") as lokasi:
        uji(Path(sys.argv[1]).resolve(strict=True), Path(lokasi))
