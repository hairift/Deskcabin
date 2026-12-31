const tombol = document.querySelector("#tema");
const akar = document.documentElement;
const pilihanSistem = matchMedia("(prefers-color-scheme: dark)");
const kurangiGerak = matchMedia("(prefers-reduced-motion: reduce)");
let pilihan;

try {
  pilihan = localStorage.getItem("deskcabin-tema");
} catch {
  // Tetap bisa berganti tema saat penyimpanan situs diblokir.
}

function terapkan(tema) {
  akar.dataset.tema = tema;
  const tujuan = tema === "gelap" ? "terang" : "gelap";
  tombol.setAttribute("aria-label", "Aktifkan tema " + tujuan);
  tombol.title = tombol.getAttribute("aria-label");
}

function ikutiSistem() {
  terapkan(pilihan || (pilihanSistem.matches ? "gelap" : "terang"));
}

// Jari-jari tiap titik berbeda agar sapuan dari kanan atas menyerupai tepi tinta.
function tepiTinta(lebar, jari, waktu) {
  const titik = [lebar + "px 0px"];
  for (let i = 0; i <= 540; i++) {
    const sudut = i * Math.PI / 1080;
    const lekuk = .055 * Math.sin(17 * sudut + waktu) + .042 * Math.sin(38 * sudut);
    const riak = .022 * Math.cos(93 * sudut + waktu) + .012 * Math.sin(201 * sudut);
    const pusaran = Math.sin(2 * sudut) * (.026 * Math.sin(75 * sudut + waktu)
      + .012 * Math.cos(178 * sudut - waktu));
    const panjang = jari * (1 + lekuk + riak);
    const x = lebar - panjang * Math.cos(sudut + pusaran);
    const y = panjang * Math.sin(sudut + pusaran);
    titik.push(x.toFixed(2) + "px " + y.toFixed(2) + "px");
  }
  return "polygon(" + titik.join(",") + ")";
}

async function gantiTema() {
  pilihan = akar.dataset.tema === "gelap" ? "terang" : "gelap";
  try {
    localStorage.setItem("deskcabin-tema", pilihan);
  } catch {
    // Pilihan cukup berlaku hingga halaman ditutup.
  }
  if (!document.startViewTransition || kurangiGerak.matches) {
    terapkan(pilihan);
    return;
  }
  const transisi = document.startViewTransition(() => terapkan(pilihan));
  try {
    await transisi.ready;
    const lebar = innerWidth;
    const jarak = Math.hypot(lebar, innerHeight) * 1.27;
    const bingkai = Array.from({ length: 13 }, (_, i) => ({
      clipPath: tepiTinta(lebar, jarak * i / 12, i / 3),
    }));
    akar.animate(bingkai, {
      duration: 1500,
      easing: "cubic-bezier(.42,0,.3,1)",
      pseudoElement: "::view-transition-new(root)",
    });
  } catch {
    // Peramban dapat melewati transisi saat tab tersembunyi atau tombol ditekan lagi.
    transisi.skipTransition();
  }
}

ikutiSistem();
pilihanSistem.addEventListener("change", ikutiSistem);
tombol.hidden = false;
tombol.addEventListener("click", gantiTema);

// Jika galeri belum tersedia atau gagal dimuat, tautan unduh tetap dapat digunakan.
const pratinjau = document.querySelector("figure img");
function periksaGaleri() {
  pratinjau.closest("figure").hidden = pratinjau.naturalWidth === 0;
}
if (pratinjau.complete) periksaGaleri();
else pratinjau.addEventListener("error", periksaGaleri);
