using System.Text.Json.Serialization;

namespace Laboratory_5.Models
{
    public class Customer
    {
        public Guid CustomerId { get; set; }
        public string? Surname { get; set; }
        public string? Name { get; set; }
        public string? Patronymic { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        [JsonIgnore]
        public ICollection<Order>? Orders { get; set; }

    }
}
