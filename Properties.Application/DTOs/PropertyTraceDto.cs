namespace Properties.Application.DTOs
{
    public class PropertyTraceDto
    {
        public string Id { get; set; } = string.Empty;
        public DateTime DateSale { get; set; } = DateTime.UtcNow;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public decimal Tax { get; set; } = 0;
        public string IdProperty { get; set; } = string.Empty;
    }
}