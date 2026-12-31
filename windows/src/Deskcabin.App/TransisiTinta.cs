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
    private int urutan;
    private Image? lapisan;

    public async Task UbahAsync(Grid akar, Action terapkan)
    {
        var giliran = ++urutan;
        if (lapisan is not null) akar.Children.Remove(lapisan);
        lapisan = null;
        if (!Motion.Enabled || !akar.IsLoaded || akar.ActualWidth < 1 || akar.ActualHeight < 1)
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
            diterapkan = true;
            terapkan();

            var waktu = Stopwatch.StartNew();
            var langkah = 0;
            while (langkah < batas.Length && giliran == urutan && akar.IsLoaded && Motion.Enabled)
            {
                var tujuan = Math.Min(batas.Length, (int)(waktu.Elapsed.TotalMilliseconds * batas.Length / 1450));
                if (tujuan > langkah)
                {
                    while (langkah < tujuan)
                        foreach (var i in batas[langkah++])
                            warna[i] = warna[i + 1] = warna[i + 2] = warna[i + 3] = 0;
                    Gambar();
                }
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
        var batas = Enumerable.Range(0, 128).Select(_ => new List<int>()).ToArray();
        var acak = new Random(79);
        var pola = Enumerable.Range(0, 256 * 256).Select(_ => acak.NextDouble() - 0.5).ToArray();
        double Riak(double x, double y)
        {
            var i = (int)x;
            var j = (int)y;
            var u = x - i;
            var v = y - j;
            double Baris(int k) => pola[i + k * 256] * (1 - u) + pola[i + 1 + k * 256] * u;
            return Baris(j) * (1 - v) + Baris(j + 1) * v;
        }

        var latar = gelap ? 29 : 244;
        for (var y = 0; y < tinggi; y++)
        for (var x = 0; x < lebar; x++)
        {
            var i = (x + y * lebar) * 4;
            // Latar Mica sistem tidak ikut tersalin oleh RenderTargetBitmap.
            var tambahan = (255 - piksel[i + 3]) * latar / 255;
            for (var c = 0; c < 3; c++) piksel[i + c] = (byte)Math.Min(255, piksel[i + c] + tambahan);
            piksel[i + 3] = 255;

            var u = 1 - (double)x / lebar;
            var v = (double)y / tinggi;
            var jarak = Math.Sqrt((u * u + v * v) * 0.5);
            var ombak = 0.19 * Riak(u * 9, v * 6) + 0.09 * Riak(u * 31, v * 24)
                + 0.045 * Riak(u * 89, v * 73) + 0.025 * Riak(u * 208, v * 167);
            var posisi = jarak + ombak * Math.Clamp(jarak * 5, 0, 1);
            batas[Math.Clamp((int)(posisi * 122), 0, 127)].Add(i);
        }
        return batas;
    }
}
