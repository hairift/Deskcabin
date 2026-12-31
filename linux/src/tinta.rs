//! Pergantian tema memakai salinan sekali pakai. Tampilan baru tetap menerima masukan.

use gtk4::{self as gtk, cairo, glib, prelude::*};
use std::time::Instant;

const DURASI: f64 = 1.48;

/// Batas tinta bergerak serong dari pojok kanan atas. Frekuensi berlapis
/// membuat tepinya berlekuk tanpa mengacak ulang pola di setiap bingkai.
fn batas(x: f64, lebar: f64, tinggi: f64, waktu: f64) -> f64 {
    let t = waktu * waktu * (3.0 - 2.0 * waktu);
    let fase = x * 0.038 + t * 9.0;
    let riak = fase.sin() + 0.49 * (fase * 2.7).sin() + 0.26 * (fase * 8.1).cos() + 0.13 * (fase * 17.1).sin();
    tinggi * (3.0 * t + x / lebar - 2.0 + t * (1.0 - t) * 0.34 * riak)
}

pub fn sebarkan(lapisan: &gtk::Overlay) {
    let Some(ruang) = lapisan.child() else { return };
    if !ruang.is_mapped() || !ruang.settings().is_gtk_enable_animations() {
        return;
    }
    let (w, h) = (ruang.width(), ruang.height());
    if w <= 0 || h <= 0 || w.saturating_mul(h) > 16_000_000 {
        return;
    }
    let jepretan = gtk::Snapshot::new();
    lapisan.snapshot_child(&ruang, &jepretan);
    let Some(node) = jepretan.to_node() else { return };
    let Ok(gambar) = cairo::ImageSurface::create(cairo::Format::ARgb32, w, h) else { return };
    let Ok(konteks) = cairo::Context::new(&gambar) else { return };
    node.draw(&konteks);
    // Klik berulang menggantikan animasi sebelumnya.
    if let Some(lama) = ruang.next_sibling().filter(|w| w.has_css_class("dc-tinta")) {
        lapisan.remove_overlay(&lama);
    }
    let tinta = gtk::DrawingArea::new();
    tinta.add_css_class("dc-tinta");
    tinta.set_can_target(false);
    let mulai = Instant::now();
    tinta.set_draw_func(move |_, cr, lebar, tinggi| {
        let t = (mulai.elapsed().as_secs_f64() / DURASI).min(1.0);
        cr.scale(lebar as f64 / w as f64, tinggi as f64 / h as f64);
        cr.move_to(0.0, h as f64);
        for x in (0..=w + 2).step_by(2) {
            cr.line_to(x as f64, batas(x as f64, w as f64, h as f64, t));
        }
        cr.line_to(w as f64, h as f64);
        cr.close_path();
        cr.clip();
        if cr.set_source_surface(&gambar, 0.0, 0.0).is_ok() {
            let _ = cr.paint_with_alpha(1.0 - t.powi(9));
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
    for x in 0..=1280 {
        assert!(batas(x as f64, 1280.0, 720.0, 0.0) <= 0.0);
        assert!(batas(x as f64, 1280.0, 720.0, 1.0) >= 720.0);
    }
}
