namespace OishiBite.Services
{
    public interface IRecommendationService
    {
        Task TrackUserActivityAsync(string userId, int M_Id, string type);
    }
}
