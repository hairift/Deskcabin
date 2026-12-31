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
  for (let i = 0; i <= 270; i++) {
    const sudut = i * Math.PI / 540;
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
      duration: 930,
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

const galeri = document.querySelector("#galeri");
const layar = document.querySelector("#layar");
const perbesar = document.querySelector("#perbesar");
const zoom = document.querySelector("#zoom");
const dialog = document.querySelector("dialog");
const statusGaleri = document.querySelector("figcaption [role=status]");
const tombolGaleri = [...galeri.querySelectorAll("button")];

const tinta = document.querySelector("#tinta");
const rekaman = document.querySelector("#rekaman");
const galat = document.querySelector("#galat");

function pilih(tombol) {
  const video = tombol === tinta;
  if (!video) rekaman.pause();
  perbesar.hidden = video;
  rekaman.hidden = !video;
  galat.hidden = !video || !rekaman.error;
  zoom.hidden = video || !dialog.showModal;
  for (const item of tombolGaleri) {
    item.setAttribute("aria-pressed", String(item === tombol));
  }
}

function tampilkan(gambar, tombol) {
  pilih(tombol);
  layar.src = perbesar.href = gambar.src;
  layar.alt = gambar.alt;
  statusGaleri.textContent = gambar.alt;
}

tinta.addEventListener("click", () => {
  pilih(tinta);
  statusGaleri.textContent = rekaman.getAttribute("aria-label");
  rekaman.currentTime = 0;
  rekaman.play().catch(() => {
    // Kontrol bawaan tetap tersedia jika peramban membatasi pemutaran.
    if (rekaman.error && !rekaman.hidden) galat.hidden = false;
  });
});

// Tampilkan pilihan setelah berkas tangkapan layar berhasil dimuat.
for (const tombol of galeri.querySelectorAll("[data-gambar]")) {
  const gambar = new Image();
  gambar.alt = "Papan Kanban Deskcabin dalam tema " + tombol.textContent;
  gambar.onload = () => {
    tombol.hidden = false;
    galeri.hidden = false;
    if (!layar.naturalWidth && layar.complete) tampilkan(gambar, tombol);
  };
  gambar.onerror = () => { tombol.hidden = true; };
  gambar.src = "galeri/" + tombol.dataset.gambar + ".png";
  tombol.addEventListener("click", () => tampilkan(gambar, tombol));
}

function bukaGambar() {
  const gambar = dialog.querySelector("img");
  gambar.src = layar.src;
  gambar.alt = layar.alt;
  dialog.showModal();
  gambar.parentElement.scrollTo(0, 0);
}

if (dialog.showModal) {
  zoom.hidden = false;
  zoom.addEventListener("click", bukaGambar);
  perbesar.addEventListener("click", peristiwa => {
    if (peristiwa.ctrlKey || peristiwa.metaKey || peristiwa.shiftKey) return;
    peristiwa.preventDefault();
    bukaGambar();
  });
  dialog.addEventListener("click", peristiwa => {
    if (peristiwa.target === dialog || peristiwa.target.tagName === "IMG") dialog.close();
  });
}
