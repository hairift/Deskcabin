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

        let topeng = CAShapeLayer()
        topeng.frame = lapisan.bounds
        let sapuan = CAKeyframeAnimation(keyPath: "path")
        let langkah = (0...30).map { indeks in
            lintasan(lapisan.bounds, kemajuan: CGFloat(indeks) / 30, terbalik: lapisan.isFlipped)
        }
        topeng.path = langkah.last
        lapisan.layer?.mask = topeng
        sapuan.values = langkah
        sapuan.duration = 1.5
        sapuan.timingFunction = CAMediaTimingFunction(name: .easeInEaseOut)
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
        for i in 0...200 {
            let sudut = CGFloat(i) * .pi / 400
            let gelombang = 0.075 * sin(17 * sudut) + 0.045 * cos(39 * sudut)
            let riak = 0.022 * sin(127 * sudut) + 0.012 * cos(247 * sudut)
            let radius = jarak * (1 + gelombang + riak)
            jalur.addLine(to: CGPoint(x: area.maxX - radius * cos(sudut),
                                      y: awal + arah * radius * sin(sudut)))
        }
        jalur.addLine(to: CGPoint(x: area.maxX, y: awal + arah * area.height))
        jalur.addLine(to: CGPoint(x: area.minX, y: awal + arah * area.height))
        jalur.closeSubpath()
        return jalur
    }
}
