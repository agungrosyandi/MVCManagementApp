using System.ComponentModel.DataAnnotations;
using CoreBusiness.Model;
using MVCApp.ViewModels.Validations;

namespace MVCApp.ViewModels;

public sealed class SalesViewModel
{
    [Required]
    public int? SelectedCategoryId { get; set; }

    public IEnumerable<Category> Categories { get; set; } = new List<Category>();

    [Required]
    public int? SelectedProductId { get; set; }

    [Display(Name = "Quantity")]
    [Range(1, int.MaxValue)]
    [SalesViewModelEnsureProperQuantityAttribute]
    public int QuantityToSell { get; set; }
}
