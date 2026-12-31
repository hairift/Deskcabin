using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;

namespace Deskcabin.App;

/// <summary>Meluruhkan salinan tampilan lama dari sudut kanan atas.</summary>
internal sealed class TransisiTinta
{
    private const int Tahap = 256;
    private const int LebarTepi = 6;
    private const int DurasiMs = 1500;
#if TEST_TOOLS
    // Jam simulasi hanya untuk merekam hasil render WinUI di lingkungan uji.
    internal static Func<int, Task>? Rekam { get; set; }
#endif
    private int urutan;
    private Image? lapisan;

    public async Task UbahAsync(Grid akar, Action terapkan)
    {
        var giliran = ++urutan;
        if (lapisan is not null) akar.Children.Remove(lapisan);
        lapisan = null;
#if TEST_TOOLS
        var rekam = Rekam;
        var bingkai = 0;
        bool Animasi() => rekam != null || Motion.Enabled;
#else
        static bool Animasi() => Motion.Enabled;
#endif
        if (!Animasi() || !akar.IsLoaded || akar.ActualWidth < 1 || akar.ActualHeight < 1)
        {
            terapkan();
            return;
        }

        var diterapkan = false;
        try
        {
            var salinan = new RenderTargetBitmap();
            var skala = Math.Min(1, 1500 / Math.Max(akar.ActualWidth, akar.ActualHeight));
            await salinan.RenderAsync(akar, (int)(akar.ActualWidth * skala), (int)(akar.ActualHeight * skala));
            var warna = (await salinan.GetPixelsAsync()).ToArray();
            if (giliran != urutan || !akar.IsLoaded) return;
            var lebar = salinan.PixelWidth;
            var tinggi = salinan.PixelHeight;
            var gelap = akar.ActualTheme == ElementTheme.Dark;
            var batas = await Task.Run(() => SusunTinta(warna, lebar, tinggi, gelap));
            if (giliran != urutan || !akar.IsLoaded) return;
            var asal = (byte[])warna.Clone();
            var kanvas = new WriteableBitmap(lebar, tinggi);
            using var aliran = kanvas.PixelBuffer.AsStream();
            void Gambar()
            {
                aliran.Position = 0;
                aliran.Write(warna);
                kanvas.Invalidate();
            }
            Gambar();
            lapisan = new Image
            {
                Source = kanvas,
                Stretch = Stretch.Fill,
                IsHitTestVisible = false,
                FlowDirection = FlowDirection.LeftToRight,
            };
            Grid.SetRowSpan(lapisan, akar.RowDefinitions.Count);
            Canvas.SetZIndex(lapisan, 1000);
            akar.Children.Add(lapisan);
            // Tunggu lapisan lama tersusun sebelum mengganti palet di bawahnya.
            akar.UpdateLayout();
            await Task.Delay(20);
            if (giliran != urutan || !akar.IsLoaded) return;
            diterapkan = true;
            terapkan();

            var waktu = Stopwatch.StartNew();
            var langkah = 0;
            const int akhir = Tahap + LebarTepi;
            while (langkah < akhir && giliran == urutan && akar.IsLoaded && Animasi())
            {
                var milidetik = waktu.Elapsed.TotalMilliseconds;
#if TEST_TOOLS
                if (rekam != null) milidetik = bingkai * 1000.0 / 30;
#endif
                var t = Math.Min(1.0, milidetik / DurasiMs);
                var tujuan = (int)(akhir * (t * 0.4 + t * t * (3 - 2 * t) * 0.6));
                if (tujuan > langkah)
                {
                    // Redupkan kanal BGRA bersama agar batas tinta tidak berpendar.
                    for (var k = Math.Max(0, langkah - LebarTepi); k < Math.Min(tujuan, Tahap); k++)
                    {
                        var sisa = Math.Max(0, LebarTepi + k - tujuan);
                        foreach (var i in batas[k])
                        {
                            for (var c = i; c < i + 4; c++)
                                warna[c] = (byte)(asal[c] * sisa / LebarTepi);
                        }
                    }
                    langkah = tujuan;
                    Gambar();
                }
#if TEST_TOOLS
                if (rekam != null)
                {
                    await rekam(bingkai++);
                    continue;
                }
#endif
                await Task.Delay(16);
            }
        }
        catch (Exception galat)
        {
            // Penggantian tema tetap berjalan jika perangkat grafis tidak bisa menangkap jendela.
            Program.Log(galat.Message);
        }
        finally
        {
            if (giliran == urutan)
            {
                if (lapisan is not null) akar.Children.Remove(lapisan);
                lapisan = null;
                if (!diterapkan && akar.IsLoaded) terapkan();
            }
        }
    }

    private static List<int>[] SusunTinta(byte[] piksel, int lebar, int tinggi, bool gelap)
    {
        // Hitung sekali agar tiap bingkai hanya memproses tepi yang sedang bergerak.
        var batas = Enumerable.Range(0, Tahap).Select(_ => new List<int>()).ToArray();
        var acak = new Random(79);
        var pola = Enumerable.Range(0, 256 * 256).Select(_ => acak.NextDouble() - 0.5).ToArray();
        double Riak(double x, double y)
        {
            var i = (int)x;
            var j = (int)y;
            var u = x - i;
            var v = y - j;
            u *= u * (3 - 2 * u);
            v *= v * (3 - 2 * v);
            double Baris(int k) => pola[i + k * 256] * (1 - u) + pola[i + 1 + k * 256] * u;
            return Baris(j) * (1 - v) + Baris(j + 1) * v;
        }

        int[] latar = gelap ? [34, 37, 32] : [240, 245, 246];
        for (var y = 0; y < tinggi; y++)
        for (var x = 0; x < lebar; x++)
        {
            var i = (x + y * lebar) * 4;
            // Latar Mica sistem tidak ikut tersalin oleh RenderTargetBitmap.
            var transparansi = 255 - piksel[i + 3];
            for (var c = 0; c < 3; c++)
                piksel[i + c] = (byte)Math.Min(255, piksel[i + c] + transparansi * latar[c] / 255);
            piksel[i + 3] = 255;

            var u = 1 - (double)x / lebar;
            var v = (double)y / tinggi;
            var jarak = Math.Sqrt((u * u + v * v) * 0.5);
            var lengkung = Riak(u * 12 + 2, v * 8 + 1);
            var ombak = 0.23 * Riak(u * 9, v * 6)
                + 0.105 * Riak(1 + u * 31 + lengkung, 1 + v * 24 - lengkung)
                + 0.066 * Riak(3 + u * 89 + 5 * lengkung, 3 + v * 73 - 5 * lengkung)
                + 0.029 * Riak(u * 208, v * 167);
            var posisi = jarak + ombak * Math.Clamp(5 * Math.Min(jarak, 1 - jarak), 0, 1);
            batas[Math.Clamp((int)(posisi * Tahap), 0, Tahap - 1)].Add(i);
        }
        return batas;
    }
}
