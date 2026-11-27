using NZWalks.Api.Data;
using NZWalks.Api.Models.Domain;

namespace NZWalks.Api.Repositories
{
    public interface IRegionRepository
    {
     Task<IEnumerable<Region>>GetAllAsync();

    }
}
