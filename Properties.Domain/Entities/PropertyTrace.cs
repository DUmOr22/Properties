namespace Properties.Domain.Entities
{
    public class PropertyTrace
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime DateSale { get; set; } = DateTime.UtcNow;
        public string Name { get; set; } = string.Empty;
        public decimal Value { get; set; } = 0;
        public decimal Tax { get; set; } = 0;
        public Guid IdProperty { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}