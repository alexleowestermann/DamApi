using DamApi.Repositories;
using DAMAPI.Models;

namespace DamApi.Repositories;

public class InMemoryAssetRepository : IAssetRepository
{
    private readonly List<Asset> _assets = new();
    private int _nextId = 1;

    public int Add(Asset asset)
    {
        asset.Id = _nextId++;
        _assets.Add(asset);
        return asset.Id;
    }

     public Asset? GetById(int id) => _assets.FirstOrDefault(a => a.Id == id);

    public IEnumerable<Asset> GetAll() => _assets.OrderBy(a => a.Id);

    public IEnumerable<Asset> FindByTags(IEnumerable<string>? tags)
    {
        var set = new HashSet<string>(tags ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
        if (set.Count == 0) return GetAll();
        return _assets.Where(a => a.Tags.Any(t => set.Contains(t)));
    }

    public bool Update(Asset asset)
    {
        var existing = GetById(asset.Id);
        if (existing is null) return false;
        existing.fileName = asset.fileName;
        existing.Tags = asset.Tags ?? new();
        return true;
    }

    public bool Remove(int id)
    {
        var a = GetById(id);
        if (a is null) return false;
        _assets.Remove(a);
        return true;
    }

}