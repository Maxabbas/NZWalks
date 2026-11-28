using Microsoft.EntityFrameworkCore;
using NZWalks.Api.Data;
using NZWalks.Api.Models.Domain;
using System.Threading.Tasks;

namespace NZWalks.Api.Repositories
{
    public class RegionRepository : IRegionRepository
    {
        private readonly NZWalksDbContext _context;

        public RegionRepository(NZWalksDbContext context)
        {
            _context = context;
        }

        public async Task<Region> AddAsync(Region region)
        {
            region.Id=Guid.NewGuid();
            await _context.Regions.AddAsync(region);
            await _context.SaveChangesAsync();
            return region;
        }

        public async Task<Region> DeleteAsync(Guid id)
        {
            var region = await GetAsyc(id);
            if(region == null)
            {
                return null;
            }

            _context.Regions.Remove(region);
           await _context.SaveChangesAsync();

            return region;
        }

        public async Task<IEnumerable<Region>> GetAllAsync()
        {
          return await _context.Regions.ToListAsync();
        }

        public async Task<Region> GetAsyc(Guid id)
        {
            return await _context.Regions.FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<Region> UpdateAsync(Guid id, Region region)
        {
            var existingRegion = await GetAsyc(id);
            if (existingRegion == null)
            {
                return null;
            }

            existingRegion.Code=region.Code;
            existingRegion.Name=region.Name;
            existingRegion.Area=region.Area;
            existingRegion.Long=region.Long;
            existingRegion.Lat=region.Lat;
            existingRegion.Population=region.Population;
            await _context.SaveChangesAsync();

            return existingRegion;
        }
    }
}
