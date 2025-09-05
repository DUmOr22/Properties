namespace Properties.Domain.ValueObjects
{
    public class PropertyFilter
    {
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 10;
        public string? SortBy { get; set; } = "name";
        public string? SortOrder { get; set; } = "asc";
        public string? Search { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? CodeInternal { get; set; }
        public string? OwnerId { get; set; }
        public string? OwnerName { get; set; }
        public decimal? PriceFrom { get; set; }
        public decimal? PriceTo { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public bool? HasImages { get; set; }
    }
}