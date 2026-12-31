import AppKit
import QuartzCore

/// Penutup ini melewatkan klik sehingga pintasan dan tombol tetap bekerja selama transisi.
private final class LapisanTinta: NSImageView {
    override func hitTest(_ point: NSPoint) -> NSView? { nil }
}

@MainActor
enum TransisiTinta {
    static func terapkan(_ pilihan: AppAppearance, animasi: Bool) {
        let tujuan = pilihan.nsAppearance
        guard NSApp.appearance?.name != tujuan?.name else { return }
        // Simpan satu bingkai sebelum AppKit menggambar ulang kedua jendela.
        if animasi && !NSWorkspace.shared.accessibilityDisplayShouldReduceMotion {
            for jendela in NSApp.windows where jendela.isVisible && jendela.canBecomeMain {
                if let isi = jendela.contentView { buka(isi) }
            }
        }
        NSApp.appearance = tujuan
    }

    private static func buka(_ isi: NSView) {
        for lapisan in isi.subviews where lapisan is LapisanTinta { lapisan.removeFromSuperview() }
        let area = isi.bounds
        guard area.width > 0, area.height > 0,
              let salinan = isi.bitmapImageRepForCachingDisplay(in: area) else { return }
        isi.cacheDisplay(in: area, to: salinan)
        let gambar = NSImage(size: area.size)
        gambar.addRepresentation(salinan)
        let lapisan = LapisanTinta(frame: area)
        lapisan.image = gambar
        lapisan.imageScaling = .scaleAxesIndependently
        lapisan.autoresizingMask = [.width, .height]
        lapisan.wantsLayer = true
        lapisan.setAccessibilityElement(false)
        isi.addSubview(lapisan, positioned: .above, relativeTo: nil)

        // Matikan interpolasi implisit pada bingkai awal supaya tema baru tidak berkedip.
        CATransaction.begin()
        CATransaction.setDisableActions(true)
        defer { CATransaction.commit() }
        let topeng = CAShapeLayer()
        topeng.frame = lapisan.bounds
        let sapuan = CAKeyframeAnimation(keyPath: "path")
        let langkah = (0...24).map { indeks in
            lintasan(lapisan.bounds, kemajuan: CGFloat(indeks) / 24, terbalik: lapisan.isFlipped)
        }
        topeng.path = langkah.last
        lapisan.layer?.mask = topeng
        sapuan.values = langkah
        sapuan.duration = 1.5
        sapuan.timingFunction = CAMediaTimingFunction(controlPoints: 0.35, 0.03, 0.38, 1)
        topeng.add(sapuan, forKey: "tinta")
        DispatchQueue.main.asyncAfter(deadline: .now() + sapuan.duration) { [weak lapisan] in
            lapisan?.removeFromSuperview()
        }
    }

    /// Lebar sapuan berubah menurut sudut agar pinggir tinta membentuk lekukan kecil dan besar.
    private static func lintasan(_ area: CGRect, kemajuan: CGFloat, terbalik: Bool) -> CGPath {
        let jalur = CGMutablePath()
        let diagonal = hypot(area.width, area.height)
        let jarak = diagonal * kemajuan * 1.22
        let awal = terbalik ? area.minY : area.maxY
        let arah: CGFloat = terbalik ? 1 : -1
        jalur.move(to: CGPoint(x: area.minX, y: awal))
        let fase = 4 * kemajuan
        for i in 0...540 {
            let sudut = CGFloat(i) * .pi / 1080
            let gelombang = 0.055 * sin(17 * sudut + fase) + 0.042 * sin(38 * sudut)
            let riak = 0.022 * cos(93 * sudut + fase) + 0.012 * sin(201 * sudut)
            let pusaran = 0.026 * sin(75 * sudut + fase) + 0.012 * cos(178 * sudut - fase)
            let arahTinta = sudut + sin(2 * sudut) * pusaran
            let radius = jarak * (1 + gelombang + riak)
            jalur.addLine(to: CGPoint(x: area.maxX - radius * cos(arahTinta),
                                      y: awal + arah * radius * sin(arahTinta)))
        }
        jalur.addLine(to: CGPoint(x: area.maxX, y: awal + arah * area.height))
        jalur.addLine(to: CGPoint(x: area.minX, y: awal + arah * area.height))
        jalur.closeSubpath()
        return jalur
    }
}
