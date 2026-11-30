using Microsoft.EntityFrameworkCore;
using NZWalks.Api.Data;
using NZWalks.Api.Models.Domain;

namespace NZWalks.Api.Repositories
{
    public class WalkDifficultyRepository : IWalkDifficultyRepository
    {
        private readonly NZWalksDbContext _context;

        public WalkDifficultyRepository(NZWalksDbContext context)
        {
            _context = context;
        }

        public async Task<WalkDifficulty> AddAsync(WalkDifficulty waikDifficulty)
        {
            waikDifficulty.Id = Guid.NewGuid();
            await _context.WalkDifficulty.AddAsync(waikDifficulty);
            await _context.SaveChangesAsync();
            return waikDifficulty;
        }

        public async Task<WalkDifficulty> DeleteAsync(Guid id)
        {
            var walkdifficulty =await _context.WalkDifficulty.FindAsync(id);
            if (walkdifficulty==null)
            {
                return null;
            }
            _context.WalkDifficulty.Remove(walkdifficulty);
            await _context.SaveChangesAsync();
            return walkdifficulty;
        }

        public async Task<IEnumerable<WalkDifficulty>> GetAllAsync()
        {
          return await _context.WalkDifficulty.ToListAsync();
        }

        public async Task<WalkDifficulty> GetAsync(Guid id)
        {
            return await _context.WalkDifficulty.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<WalkDifficulty> UpdateAsync(Guid id, WalkDifficulty waikDifficulty)
        {
            var difficulty = await _context.WalkDifficulty.FindAsync(id);
            if (difficulty == null)
            {
                return null;
            }
            difficulty.Code = waikDifficulty.Code;
            await _context.SaveChangesAsync();
            return difficulty;
        }
    }
}
