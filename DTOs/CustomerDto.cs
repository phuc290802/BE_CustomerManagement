namespace CustomerManagementAPI.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCustomerDto
    {
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public string Status { get; set; } = "Mới";
    }

    public class UpdateCustomerDto
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Source { get; set; }
        public string? Status { get; set; }
    }
}