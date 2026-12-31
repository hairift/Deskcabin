namespace Deskcabin.Core;

/// <summary>Palet bawaan disimpan sebagai tiga warna biasa agar tetap bisa disunting dan diekspor.</summary>
public sealed record PaletProyek(string Nama, ThemeMode Mode, string[] Warna, string Terang, string Gelap)
{
    public static readonly PaletProyek Laguna = new("Laguna", ThemeMode.Auto,
        ["#DCE6DF", "#89A99B", "#315C50"], "#DFE7DE", "#26352D");
    public static readonly PaletProyek Senja = new("Senja", ThemeMode.Auto,
        ["#ECE0D6", "#C08C6B", "#814D3C"], "#ECE0D6", "#43332D");
    public static readonly IReadOnlyList<PaletProyek> Semua = [Laguna, Senja];

    public static PaletProyek? Kenali(SpaceTheme tema) =>
        Semua.FirstOrDefault(p => tema.Stops.SequenceEqual(p.Warna, StringComparer.OrdinalIgnoreCase));

    public Project Terapkan(Project proyek) => proyek with
    {
        Color = Warna[0], ThemeColors = Warna.ToList(), ThemeMode = Mode, ThemeIntensity = 76, ThemeGrain = 0,
    };

    public string Latar(bool gelap, double intensitas)
    {
        var dasar = gelap ? Gelap : Terang;
        if (Math.Abs(intensitas - 0.76) < 0.001) return dasar;
        if (intensitas < 0.76) return Hsb.Mix(gelap ? "#202522" : "#F6F5F0", dasar, intensitas / 0.76);
        return Hsb.Mix(dasar, Warna[1], (intensitas - 0.76) * 1.5);
    }
}
