//! Pergantian tema memakai salinan sekali pakai. Tampilan baru tetap menerima masukan.

use gtk4::{self as gtk, cairo, glib, prelude::*};
use std::time::Instant;

const DURASI: f64 = 1.48;

/// Hitung waktu kedatangan tinta dari kanan atas pada kisi kecil sekali saja.
/// Riak berbeda skala memecah tepian menjadi bercak, tanpa kedip acak antarbingkai.
fn peta_tinta(lebar: i32, tinggi: i32) -> Vec<u8> {
    let mut peta = Vec::with_capacity((lebar * tinggi) as usize);
    for y in 0..tinggi {
        let v = y as f32 / tinggi as f32;
        for x in 0..lebar {
            let u = 1.0 - x as f32 / lebar as f32;
            let jarak = u.hypot(v) * std::f32::consts::FRAC_1_SQRT_2;
            let riak = (u * 21.0 + v * 17.0).sin() * (v * 29.0 - u * 11.0).cos()
                + 0.51 * (u * 64.0 - v * 23.0).cos() * (v * 73.0 + u * 46.0).sin()
                + 0.23 * (u * 175.0 + v * 97.0).sin() * (v * 93.0 - u * 111.0).cos();
            let waktu = jarak + 0.32 * riak * jarak * (1.0 - jarak);
            peta.push((waktu * 243.0) as u8);
        }
    }
    peta
}

fn kepekatan(waktu: u8, fase: f32) -> u8 {
    ((waktu as f32 + 12.0 - fase * 255.0) * (255.0 / 12.0)).clamp(0.0, 255.0) as u8
}

pub fn sebarkan(lapisan: &gtk::Overlay) {
    let Some(ruang) = lapisan.child() else { return };
    let lama = ruang.next_sibling().filter(|w| w.has_css_class("dc-tinta"));
    if !ruang.is_mapped() || !ruang.settings().is_gtk_enable_animations() {
        if let Some(lama) = lama {
            lapisan.remove_overlay(&lama);
        }
        return;
    }
    let (w, h) = (ruang.width(), ruang.height());
    if w <= 0 || h <= 0 || w.saturating_mul(h) > 16_000_000 {
        return;
    }
    let jepretan = gtk::Snapshot::new();
    lapisan.snapshot_child(&ruang, &jepretan);
    // Jika tema berubah lagi di tengah transisi, gunakan komposisi yang sedang terlihat.
    if let Some(lama) = lama {
        if lama.width() > 0 {
            lapisan.snapshot_child(&lama, &jepretan);
        }
        lapisan.remove_overlay(&lama);
    }
    let Some(node) = jepretan.to_node() else { return };
    let Ok(gambar) = cairo::ImageSurface::create(cairo::Format::ARgb32, w, h) else { return };
    let Ok(konteks) = cairo::Context::new(&gambar) else { return };
    node.draw(&konteks);
    // Format A8 perlu lebar kelipatan empat. Sisakan satu piksel tepi untuk interpolasi.
    let kolom = ((w / 4 + 5) / 4 * 4).clamp(4, 640);
    let baris = (h / 4 + 2).clamp(4, 400);
    let peta = peta_tinta(kolom, baris);
    let tinta = gtk::DrawingArea::new();
    tinta.add_css_class("dc-tinta");
    tinta.set_can_target(false);
    let mulai = Instant::now();
    tinta.set_draw_func(move |_, cr, lebar, tinggi| {
        let t = (mulai.elapsed().as_secs_f64() / DURASI).min(1.0);
        cr.scale(lebar as f64 / w as f64, tinggi as f64 / h as f64);
        let alfa: Vec<u8> = peta.iter().map(|&nilai| kepekatan(nilai, t as f32)).collect();
        let Ok(masker) = cairo::ImageSurface::create_for_data(alfa, cairo::Format::A8, kolom, baris, kolom) else {
            return;
        };
        if cr.set_source_surface(&gambar, 0.0, 0.0).is_ok() {
            cr.scale(w as f64 / (kolom - 2) as f64, h as f64 / (baris - 2) as f64);
            let _ = cr.mask_surface(&masker, -1.0, -1.0);
        }
    });
    lapisan.add_overlay(&tinta);
    let induk = lapisan.downgrade();
    tinta.add_tick_callback(move |area, _| {
        if mulai.elapsed().as_secs_f64() >= DURASI {
            if let Some(induk) = induk.upgrade() {
                induk.remove_overlay(area);
            }
            glib::ControlFlow::Break
        } else {
            area.queue_draw();
            glib::ControlFlow::Continue
        }
    });
}

#[test]
fn tinta_menutup_seluruh_jendela() {
    let peta = peta_tinta(320, 180);
    assert!(peta[319] < peta[179 * 320]);
    for nilai in peta {
        assert_eq!(kepekatan(nilai, 0.0), 255);
        assert_eq!(kepekatan(nilai, 1.0), 0);
        assert!(kepekatan(nilai, 0.4) >= kepekatan(nilai, 0.5));
    }
}
