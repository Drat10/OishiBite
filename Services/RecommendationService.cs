using OishiBite.Data;
using OishiBite.Models.RecommendModels;
using Microsoft.EntityFrameworkCore;

namespace OishiBite.Services
{
    public class RecommendationService : IRecommendationService
    {
        private readonly ApplicationDbContext _context;

        public RecommendationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task TrackUserActivityAsync(string userId, int menuId, string type)
        {
            var existing = await _context.Recommendations.FirstOrDefaultAsync(r =>
                r.UserID == userId && r.M_Id == menuId && r.Type == type);

            if (existing != null)
            {
                existing.V_Count += 1;
                existing.UpdatedAt = DateTime.Now;
            }
            else
            {
                await _context.Recommendations.AddAsync(new Recommendation
                {
                    UserID = userId,
                    M_Id = menuId,
                    Type = type,
                    V_Count = 1,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsOrdered = false
                });
            }

            await _context.SaveChangesAsync();
        }
    }
}