using Microsoft.EntityFrameworkCore;
using OishiBite.Data;
using OishiBite.Models.RecommendModels;

namespace OishiBite.Services
{
    public class TrendingService : ITrendingService
    {
        private readonly ApplicationDbContext _context;

        public TrendingService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task TrackTrendingAsync(int M_Id)
        {
            var existing = await _context.Trendings.FirstOrDefaultAsync(t => t.M_Id == M_Id);

            if (existing != null)
            {
                existing.TotalViews += 1;
                existing.TrendingScore += 1;
                existing.LastUpdated = DateTime.Now;
            }
            else
            {
                await _context.Trendings.AddAsync(new Trendings
                {
                    M_Id = M_Id,
                    TotalViews = 1,
                    TrendingScore = 1,
                    OrderCount = 0,
                    LastUpdated = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
        }

        public async Task UpdateAllTrendingScoresAsync()
        {
            var trendings = await _context.Trendings.ToListAsync();

            foreach (var item in trendings)
            {
                double hours = (DateTime.Now - item.LastUpdated).TotalHours;
                double decay = Math.Pow(0.97, hours);
                item.TrendingScore = ((item.TotalViews * 0.4) + (item.OrderCount * 0.6)) * decay;
                item.LastUpdated = DateTime.Now;
            }

            await _context.SaveChangesAsync();
        }
    }
}