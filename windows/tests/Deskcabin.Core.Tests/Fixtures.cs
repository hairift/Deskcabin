using Deskcabin.Core;

namespace Deskcabin.Core.Tests;

public sealed class TempStore : IDisposable
{
    public string Folder { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "deskcabin-tests-" + Guid.NewGuid().ToString("N"));
    public string Path => System.IO.Path.Combine(Folder, "Deskcabin.sqlite");
    public ProjectStore Store { get; }

    public TempStore(bool seeded = false)
    {
        Directory.CreateDirectory(Folder);
        Store = ProjectStore.Open(Path);
        if (seeded) SeedData.FillIfEmpty(Store);
    }

    public AppModel Model(AppSettings? settings = null) => new(Store, Path, settings ?? AppSettings.InMemory());

    public void Dispose()
    {
        Store.Dispose();
        try { Directory.Delete(Folder, recursive: true); }
        catch (IOException) { }
    }
}
