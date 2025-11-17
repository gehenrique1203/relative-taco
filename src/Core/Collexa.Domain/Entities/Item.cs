using System.ComponentModel.DataAnnotations;

namespace Collexa.Domain.Entities;

public class Item
{
    [Key]
    public Guid Id { get; set; }

    // Foreign Key to the Collection
    public Guid CollectionId { get; set; }
    public virtual Collection Collection { get; set; }

    // Navigation property for custom field values
    public virtual ICollection<FieldValue> FieldValues { get; set; } = new List<FieldValue>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
