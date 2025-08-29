public class SpecialDeal
{
    public int Id { get; set; }
    public string? Title { get; set; }           
    public string? ImagePath { get; set; }
    public string? ItemName { get; set; }
    public int DiscountPercentage { get; set; }
    public int DaysRemaining { get; set; }
    public string? DealLink { get; set; }
    public bool IsActive { get; set; }           
}