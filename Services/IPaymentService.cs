namespace OishiBite.Services
{
    public interface IPaymentService
    {
        Task<bool> VerifyKhaltiPaymentAsync(string token, decimal amount);
    }
}
