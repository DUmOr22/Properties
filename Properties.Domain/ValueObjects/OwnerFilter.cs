namespace Properties.Domain.ValueObjects
{
    public class OwnerFilter
    {
        public int Page { get; set; } = 1;
        public int Limit { get; set; } = 10;
        public string? SortBy { get; set; } = "name";
        public string? SortOrder { get; set; } = "asc";
        public string? Search { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public DateTime? BirthDateFrom { get; set; }
        public DateTime? BirthDateTo { get; set; }
    }
}