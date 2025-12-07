namespace CarSalesXamarin.Models
{
    public class CarSummary
    {
        public int Id { get; set; }
        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public decimal Price { get; set; }

        public string DisplayName => $"{Make} {Model} ({Year})";
        public string FormattedPrice => $"${Price:N0}";
    }
}






