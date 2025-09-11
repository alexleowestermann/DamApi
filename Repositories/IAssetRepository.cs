using DamApi.Repositories;
using DAMAPI.Models;

namespace DamApi.Repositories;

public interface IAssetRepository
{
    int Add(Asset asset);
    Asset? GetById(int id);
    IEnumerable<Asset> GetAll();
    IEnumerable<Asset> FindByTags(IEnumerable<string>? tags);
    bool Update(Asset asset);
    bool Remove(int id);

    
}
