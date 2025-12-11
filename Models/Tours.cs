using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Laboratory_5.Models;

public class Pizza
{
    public Guid PizzaId { get; set; } = Guid.NewGuid();

    public string? Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }
    public bool IsDeleted { get; set; } = false;

    [JsonIgnore]
    public ICollection<OrderItem>? OrderItems { get; set; }
}