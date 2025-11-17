using System.ComponentModel.DataAnnotations;

namespace Collexa.Domain.Entities;

public class Collection
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    // Foreign Key for the user
    public string UserId { get; set; }

    // Navigation property for Items
    public virtual ICollection<Item> Items { get; set; } = new List<Item>();

    // Navigation property for custom field definitions
    public virtual ICollection<FieldDefinition> FieldDefinitions { get; set; } = new List<FieldDefinition>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
