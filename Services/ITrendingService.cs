namespace OishiBite.Services
{
    public interface ITrendingService
    {
        Task UpdateAllTrendingScoresAsync();
        Task TrackTrendingAsync(int M_Id);
    }
}
