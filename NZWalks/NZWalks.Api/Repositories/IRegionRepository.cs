using NZWalks.Api.Data;
using NZWalks.Api.Models.Domain;

namespace NZWalks.Api.Repositories
{
    public interface IRegionRepository
    {
        Task<IEnumerable<Region>> GetAllAsync();

        Task<Region> GetAsyc(Guid id);

        Task<Region> AddAsync(Region region);
        //Task EditAsync(Region region);
        Task<Region>UpdateAsync(Guid id, Region region);
        Task<Region>DeleteAsync(Guid id);
    }
}
