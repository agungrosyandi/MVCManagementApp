using System.ComponentModel.DataAnnotations;

namespace CoreBusiness.Model;

public sealed class Category
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // navigation property for EF core

    public List<Product>? Products { get; set; }
}
