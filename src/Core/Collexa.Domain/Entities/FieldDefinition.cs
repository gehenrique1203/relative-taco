using Collexa.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Collexa.Domain.Entities;

public class FieldDefinition
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; }

    [Required]
    public FieldType Type { get; set; }

    // Foreign Key to the Collection
    public Guid CollectionId { get; set; }
    public virtual Collection Collection { get; set; }
}
