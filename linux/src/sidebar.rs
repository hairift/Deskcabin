//! The sidebar: one project at a time, its tabs, pins, modules, and labels, and the projects along
//! the top.

use deskcabin_core::PinKind;
use gtk::prelude::*;
use gtk4 as gtk;

use crate::l10n::tr;
use crate::ui::{self, Glyph};
use crate::{A, Filter, View, dialogs};

thread_local! {
    static ILUSTRASI: Option<gtk::gdk::Texture> = gtk::gdk::Texture::from_bytes(
        &gtk::glib::Bytes::from_static(include_bytes!("../../site/miles.png"))
    ).ok();
}

fn row(icon: &impl IsA<gtk::Widget>, text: &str, trailing: &str, selected: bool, f: impl Fn() + 'static) -> gtk::Box {
    let row = ui::tab_stop(gtk::Orientation::Horizontal, 10);
    row.add_css_class("ob-row");
    if selected {
        row.add_css_class("ob-sel");
    }
    row.append(icon);
    let label = ui::lbl(text, "");
    label.set_hexpand(true);
    row.append(&label);
    if !trailing.is_empty() {
        row.append(&ui::lbl(trailing, "dim small"));
    }
    ui::on_click(&row, f);
    row
}

pub fn build(app: &A) {
    let bar = &app.sidebar;
    ui::clear(bar);
    let s = app.st.borrow();

    // Window buttons and the app name; dragging here moves the window.
    let top = ui::vbox(6);
    let controls = ui::hbox(0);
    controls.set_height_request(26);
    let lights = gtk::WindowControls::new(gtk::PackType::Start);
    lights.add_css_class("ob-lights");
    lights.set_valign(gtk::Align::Center);
    controls.append(&lights);
    top.append(&controls);
    let brand = ui::hbox(8);
    brand.set_margin_start(8);
    brand.set_margin_bottom(8);
    // The app icon chosen in Settings, as the Mac app shows its own.
    match crate::assets::icon_texture(&s.icon) {
        Some(texture) => {
            let logo = gtk::Image::from_paintable(Some(&texture));
            logo.set_pixel_size(30);
            logo.add_css_class("ob-logo");
            brand.append(&logo);
        }
        None => brand.append(&ui::icon("kanban")),
    }
    brand.append(&ui::lbl("Deskcabin", "brand"));
    let tema_jaring = s.projects.iter().any(|p| p.id == s.pid && crate::pickers::jaring_merah(&p.theme_colors));
    if tema_jaring {
        brand.append(&ui::spacer());
        brand.append(&jaring());
    }
    top.append(&brand);
    let handle = gtk::WindowHandle::new();
    handle.set_child(Some(&top));
    bar.append(&handle);

    // Pemilih proyek tetap terlihat saat daftar modul atau label digulir.
    let proyek = ui::hbox(4);
    proyek.add_css_class("dc-proyek");
    let daftar = gtk::ScrolledWindow::builder()
        .hscrollbar_policy(gtk::PolicyType::Automatic)
        .vscrollbar_policy(gtk::PolicyType::Never)
        .hadjustment(&app.adjustment("rak-proyek"))
        .hexpand(true)
        .child(&proyek)
        .build();
    let rak = ui::hbox(4);
    rak.append(&daftar);
    let a = app.clone();
    rak.append(&ui::button(&ui::icon("plus"), "bare", tr!("New project (Ctrl Shift N)"), move || {
        dialogs::edit_project(&a, None)
    }));
    bar.append(&rak);

    let a = app.clone();
    let baru = row(&ui::icon("compose"), tr!("New work item" as "sidebar"), "Ctrl N", false, move || {
        dialogs::new_task(&a, None)
    });
    baru.add_css_class("dc-baru");
    bar.append(&baru);
    let a = app.clone();
    bar.append(&row(&ui::icon("search"), tr!("Search"), "Ctrl K", false, move || dialogs::palette(&a)));

    let list = ui::vbox(1);
    list.set_margin_top(10);
    let tabs = [
        (View::Home, "home", tr!("Home")),
        (View::Overview, "grid", tr!("Overview")),
        (View::Items, "layers", tr!("Work items")),
        (View::Modules, "cube", tr!("Modules")),
        (View::Labels, "tag", tr!("Labels")),
    ];
    // A module or label row below is the selected one when the filter is just that row.
    let shortcut = s.modules.iter().any(|m| s.filter == Filter::module(&m.id))
        || s.labels.iter().any(|l| s.filter == Filter::label(&l.id));
    for (view, icon, title) in tabs {
        if view != View::Home && s.pid.is_empty() {
            continue;
        }
        let a = app.clone();
        let lambang = ui::icon(icon);
        lambang.add_css_class(&format!("dc-{icon}"));
        let tab = row(&lambang, title, "", s.view == view && !shortcut, move || a.go(view));
        if view == View::Home {
            tab.set_margin_bottom(10);
        }
        list.append(&tab);
    }

    if !s.pins.is_empty() {
        list.append(&ui::lbl(tr!("Pinned"), "section"));
    }
    for (at, pin) in s.pins.iter().enumerate() {
        let pin_row = match pin.kind {
            PinKind::Task => {
                let Some(task) = s.tasks.iter().find(|t| t.id == pin.item_id) else { continue };
                let key = s.projects.iter().find(|p| p.id == s.pid).map(|p| p.key.clone()).unwrap_or_default();
                let (a, id) = (app.clone(), task.id.clone());
                let selected = s.selected.as_ref() == Some(&task.id);
                row(
                    &ui::glyph(Glyph::Kind(task.kind), 16),
                    &task.title,
                    &format!("{key}-{}", task.number),
                    selected,
                    move || {
                        a.st.borrow_mut().view = View::Items;
                        a.select(Some(id.clone()));
                    },
                )
            }
            PinKind::Module => {
                let Some(module) = s.modules.iter().find(|m| m.id == pin.item_id) else { continue };
                let (a, id) = (app.clone(), module.id.clone());
                row(&ui::icon("cube"), &module.name, "", false, move || a.show_items(Filter::module(&id)))
            }
            // Cycles were removed from the app; the core still stores them.
            PinKind::Cycle => continue,
        };
        let (a, pin, last, target) = (app.clone(), pin.clone(), s.pins.len() - 1, pin_row.clone());
        ui::on_right_click(&pin_row, move |x, y| {
            let mut items = Vec::new();
            for (title, to) in [(tr!("Move up"), at.wrapping_sub(1)), (tr!("Move down"), at + 1)] {
                if to <= last {
                    let (a, id) = (a.clone(), pin.id.clone());
                    items.push(ui::item(title, move || {
                        a.act(a.store.move_pin(id.clone(), to as u32));
                    }));
                }
            }
            let (a, pin) = (a.clone(), pin.clone());
            items.push(ui::item(tr!("Unpin"), move || a.toggle_pin(pin.kind, &pin.item_id, true)));
            ui::context_menu(&target, x, y, items);
        });
        list.append(&pin_row);
    }

    if !s.modules.is_empty() {
        list.append(&ui::lbl(tr!("Modules"), "section"));
    }
    for module in &s.modules {
        let (a, id) = (app.clone(), module.id.clone());
        let selected = s.filter == Filter::module(&module.id);
        let module_row = row(&ui::icon("cube"), &module.name, "", selected, move || a.show_items(Filter::module(&id)));
        let (a, id, target) = (app.clone(), module.id.clone(), module_row.clone());
        let pinned = s.pins.iter().any(|p| p.kind == PinKind::Module && p.item_id == module.id);
        ui::on_right_click(&module_row, move |x, y| {
            let (a, id) = (a.clone(), id.clone());
            let pin = ui::item(if pinned { tr!("Unpin") } else { tr!("Pin") }, move || {
                a.toggle_pin(PinKind::Module, &id, pinned)
            });
            ui::context_menu(&target, x, y, vec![pin]);
        });
        list.append(&module_row);
    }

    if !s.labels.is_empty() {
        list.append(&ui::lbl(tr!("Labels"), "section"));
    }
    for label in &s.labels {
        let (a, id) = (app.clone(), label.id.clone());
        let selected = s.filter == Filter::label(&label.id);
        list.append(&row(
            &ui::glyph(Glyph::Dot(ui::Rgb::token(&label.color)), 12),
            &label.name,
            "",
            selected,
            move || a.show_items(Filter::label(&id)),
        ));
    }

    let scroller = gtk::ScrolledWindow::builder()
        .hscrollbar_policy(gtk::PolicyType::Never)
        .vadjustment(&app.adjustment("sidebar"))
        .vexpand(true)
        .child(&list)
        .build();
    bar.append(&scroller);
    // Gambar statis menempati ruang sendiri. Daftar di atasnya tetap dapat digulir.
    if tema_jaring && s.ruang_ilustrasi {
        ILUSTRASI.with(|gambar| {
            if let Some(tekstur) = gambar {
                let miles = gtk::Image::from_paintable(Some(tekstur));
                miles.set_size_request(134, 156);
                miles.set_pixel_size(156);
                miles.set_can_target(false);
                miles.set_halign(gtk::Align::Center);
                miles.set_margin_bottom(8);
                bar.append(&miles);
            }
        });
    }

    // Pintasan tema di sisi bawah, terpisah dari pemilih proyek.
    let bottom = ui::hbox(4);
    let a = app.clone();
    bottom.append(&ui::button(&ui::icon("gear"), "bare", tr!("Settings (Ctrl ,)"), move || dialogs::settings(&a)));
    bottom.append(&ui::spacer());
    for (index, project) in s.projects.iter().enumerate() {
        let (a, pid) = (app.clone(), project.id.clone());
        let tile = ui::project_tile(project, 20);
        if project.id != s.pid {
            tile.set_opacity(0.45);
        }
        let tip = if index < 9 { format!("{} (Alt {})", project.name, index + 1) } else { project.name.clone() };
        let b = ui::button(&tile, "bare", &tip, move || a.open_project(&pid));
        let (a, p, target) = (app.clone(), project.clone(), b.clone());
        ui::on_right_click(&b, move |x, y| ui::context_menu(&target, x, y, dialogs::project_items(&a, &p)));
        if project.id == s.pid {
            b.add_css_class("dc-aktif");
        }
        proyek.append(&b);
    }
    if let Some(p) = s.projects.iter().find(|p| p.id == s.pid).cloned() {
        let a = app.clone();
        bottom.append(&ui::button(
            &ui::glyph(Glyph::Symbol(ui::symbol("sparkles")), 18),
            "bare",
            tr!("Edit Theme…"),
            move || dialogs::edit_theme(&a, &p),
        ));
    }
    let gelap = app.dark();
    let (simbol, judul) = if gelap { ("sun.max.fill", tr!("Light")) } else { ("moon.stars", tr!("Dark")) };
    let a = app.clone();
    bottom.append(&ui::button(&ui::glyph(Glyph::Symbol(ui::symbol(simbol)), 18), "bare", judul, move || {
        a.st.borrow_mut().appearance = if gelap { 1 } else { 2 };
        a.save_settings();
        a.refresh();
    }));
    bar.append(&bottom);
}

/// Motif jaring di pojok identitas aplikasi, tanpa berkas gambar tambahan.
fn jaring() -> gtk::DrawingArea {
    use std::f64::consts::FRAC_PI_2;
    let bidang = gtk::DrawingArea::new();
    bidang.set_content_width(48);
    bidang.set_content_height(36);
    bidang.set_draw_func(|_, cr, w, _| {
        cr.translate(w as f64, 0.0);
        cr.set_source_rgba(0.96, 0.99, 1.0, 0.56);
        cr.set_line_width(1.05);
        let titik = |i: f64, r: f64| {
            let sudut = FRAC_PI_2 * i / 6.0;
            (-sudut.cos() * r, sudut.sin() * r)
        };
        for i in 0..=6 {
            let (x, y) = titik(i as f64, 52.0);
            cr.move_to(0.0, 0.0);
            cr.line_to(x, y);
        }
        for r in [9.0, 18.0, 29.0, 43.0] {
            cr.move_to(-r, 0.0);
            for i in 1..=6 {
                let (a, b) = titik(i as f64 - 0.5, r * 0.87);
                let (x, y) = titik(i as f64, r);
                cr.curve_to(a, b, a, b, x, y);
            }
        }
        let _ = cr.stroke();
    });
    bidang
}
