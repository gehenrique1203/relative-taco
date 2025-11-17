// This is a simplified version of the Domain Collection model for the frontend
namespace Collexa.Web.Models;

public class Collection
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
}
