using System.ComponentModel.DataAnnotations;

namespace Collexa.Domain.Entities;

public class FieldValue
{
    [Key]
    public Guid Id { get; set; }

    // Foreign Key to the Item
    public Guid ItemId { get; set; }
    public virtual Item Item { get; set; }

    // Foreign Key to the Field Definition
    public Guid FieldDefinitionId { get; set; }
    public virtual FieldDefinition FieldDefinition { get; set; }

    public string Value { get; set; }
}
