#if TEST_TOOLS
using System.Runtime.InteropServices.WindowsRuntime;
using Deskcabin.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics;
using Windows.Graphics.Imaging;
using Windows.Storage.Streams;

namespace Deskcabin.App;

internal static class Galeri
{
    internal static string? Tujuan(Launch opsi) => opsi.IsTest && opsi.Seed &&
        Environment.GetEnvironmentVariable("APP_SNAPSHOT") is { Length: > 0 } direktori
            ? direktori : null;

    internal static void Siapkan(ProjectStore data)
    {
        if (data.Projects(true).Count != 0)
            throw new InvalidOperationException("Galeri membutuhkan basis data kosong.");
        var proyek = data.CreateProject("Studio Pesisir");
        data.UpdateProject(PaletProyek.Laguna.Terapkan(proyek with { Key = "WEB", Icon = "globe" }));
        var desain = data.CreateLabel(proyek.Id, "Desain", "pink");
        var konten = data.CreateLabel(proyek.Id, "Konten", "teal");
        var teknik = data.CreateLabel(proyek.Id, "Teknis", "blue");
        var rilis = data.CreateModule(proyek.Id, "Peluncuran", "Persiapan situs baru Studio Pesisir.");
        var galeri = data.CreateModule(proyek.Id, "Portofolio", "Cerita dan foto hasil kolaborasi.");
        var kolom = data.Lanes(proyek.Id);
        void Tambah(TaskStatus status, string judul, TaskLabel label, Priority prioritas,
            TaskKind jenis, int? tenggat = null, string catatan = "")
        {
            var tugas = data.CreateTask(kolom.First(k => k.Status == status).Id, judul, false);
            data.UpdateTask(tugas with
            {
                Priority = prioritas, Kind = jenis, Notes = catatan,
                DueDate = tenggat is int hari ? Day.DaysFromToday(hari) : null,
                ModuleId = label == konten ? galeri.Id : rilis.Id,
            });
            data.SetTaskLabels(tugas.Id, new[] { label.Id });
            if (catatan.Length > 0) data.PinItem(PinKind.Task, tugas.Id);
        }
        Tambah(TaskStatus.Backlog, "Tambahkan tema malam", desain, Priority.Medium, TaskKind.Feature);
        Tambah(TaskStatus.Backlog, "Buat formulir berlangganan", teknik, Priority.Low, TaskKind.Feature);
        Tambah(TaskStatus.Backlog, "Rekam tur studio", konten, Priority.Medium, TaskKind.Task, 14);
        Tambah(TaskStatus.Todo, "Sesuaikan navigasi untuk ponsel", desain, Priority.High, TaskKind.Improvement, 1);
        Tambah(TaskStatus.Todo, "Pilih foto untuk galeri utama", konten, Priority.Medium, TaskKind.Task, 4);
        Tambah(TaskStatus.Todo, "Periksa tautan kontak", teknik, Priority.Low, TaskKind.Bug);
        Tambah(TaskStatus.Doing, "Tulis profil studio", konten, Priority.High, TaskKind.Task, 0,
            "## Cerita kami\n\nKenalkan tim dan proses kreatif di balik **Studio Pesisir**.\n\n- [x] Pilih foto tim\n- [ ] Lengkapi kutipan\n- [ ] Tautkan portofolio");
        Tambah(TaskStatus.Doing, "Kompres foto produk", teknik, Priority.Medium, TaskKind.Improvement, 2);
        Tambah(TaskStatus.Done, "Tentukan palet warna", desain, Priority.Medium, TaskKind.Task);
        Tambah(TaskStatus.Done, "Daftarkan domain", teknik, Priority.High, TaskKind.Task);
        data.PinItem(PinKind.Module, rilis.Id);
    }

    internal static async Task Rekam(MainWindow jendela, string folder)
    {
        try
        {
            Directory.CreateDirectory(folder);
            var model = jendela.Model;
            var akar = jendela.Root;
            // Ukuran desktop virtual CI dapat lebih kecil dari papan empat kolom.
            await Task.Delay(600);
            const int lebar = 1500, tinggi = 960;
            var skala = akar.XamlRoot?.RasterizationScale ?? 1;
            jendela.AppWindow.MoveAndResize(new RectInt32(0, 0, (int)(lebar * skala), (int)(tinggi * skala)));
            akar.HorizontalAlignment = HorizontalAlignment.Left;
            akar.VerticalAlignment = VerticalAlignment.Top;
            akar.Width = lebar;
            akar.Height = tinggi;
            await Task.Delay(500);
            async Task Simpan(string nama, bool susun = true)
            {
                if (susun) jendela.RenderNow();
                await Task.Delay(susun ? 750 : 40);
                akar.UpdateLayout();
                var gambar = new RenderTargetBitmap();
                await gambar.RenderAsync(akar, lebar, tinggi);
                var piksel = (await gambar.GetPixelsAsync()).ToArray();
                if (piksel.Length == 0) throw new InvalidOperationException("Jendela kosong.");
                // Komposisikan area Mica yang transparan di atas warna dasar jendela.
                var latar = akar.ActualTheme == ElementTheme.Dark ? 29 : 244;
                for (var i = 0; i < piksel.Length; i += 4)
                {
                    var tambahan = (255 - piksel[i + 3]) * latar / 255;
                    for (var c = 0; c < 3; c++) piksel[i+c] = (byte)Math.Min(255, piksel[i+c] + tambahan);
                    piksel[i+3] = 255;
                }
                using var aliran = new InMemoryRandomAccessStream();
                var png = await BitmapEncoder.CreateAsync(BitmapEncoder.PngEncoderId, aliran);
                png.SetPixelData(BitmapPixelFormat.Bgra8, BitmapAlphaMode.Ignore, (uint)gambar.PixelWidth,
                    (uint)gambar.PixelHeight, 96, 96, piksel);
                await png.FlushAsync();
                aliran.Seek(0);
                using var berkas = File.Create(Path.Combine(folder, nama + ".png"));
                await aliran.AsStreamForRead().CopyToAsync(berkas);
                Program.Log(nama);
            }
            model.Destination = Destination.Project(model.Projects.First().Id);
            model.ProjectTab = ProjectTab.WorkItems;
            await Simpan("papan");
            model.Open(model.Tasks.First(t => t.Title == "Tulis profil studio"));
            await Simpan("detail");
            model.SelectedTaskId = null;
            model.Settings.Set(SettingKey.WorkLayout, WorkLayout.List);
            await Simpan("daftar");
            model.Settings.Set(SettingKey.WorkLayout, WorkLayout.Kanban);
            model.ProjectTab = ProjectTab.Overview;
            await Simpan("ringkasan");
            model.ProjectTab = ProjectTab.Modules;
            await Simpan("modul");
            model.ProjectTab = ProjectTab.Labels;
            await Simpan("label");
            model.Destination = Destination.Home;
            await Simpan("beranda");
            model.Destination = Destination.Project(model.Projects.First().Id);
            model.ProjectTab = ProjectTab.WorkItems;
            var proyek = model.Projects.First();
            model.UpdateProject(PaletProyek.Senja.Terapkan(proyek));
            await Simpan("senja");
            model.UpdateProject(PaletProyek.Laguna.Terapkan(proyek) with { ThemeMode = ThemeMode.Auto });
            model.Settings.Set(SettingKey.Appearance, AppAppearance.Dark);
            await Task.Delay(2200);
            await Simpan("gelap");
            var selesai = new TaskCompletionSource<bool>();
            TransisiTinta.Rekam = async nomor =>
            {
                await Simpan($"tinta-{nomor:D3}", false);
                if (nomor == 45) selesai.TrySetResult(true);
            };
            model.Settings.Set(SettingKey.Appearance, AppAppearance.Light);
            await selesai.Task.WaitAsync(TimeSpan.FromSeconds(55));
            TransisiTinta.Rekam = null;
            await Simpan("terang");
        }
        catch (Exception galat)
        {
            Program.Log(galat.ToString());
        }
        finally
        {
            jendela.Close();
            Application.Current.Exit();
        }
    }
}
#endif
