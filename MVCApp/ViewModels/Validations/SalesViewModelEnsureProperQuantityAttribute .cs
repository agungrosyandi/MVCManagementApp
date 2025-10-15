using System.ComponentModel.DataAnnotations;
using UseCases.Interface.Products;

namespace MVCApp.ViewModels.Validations;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, AllowMultiple = false)]
public sealed class SalesViewModelEnsureProperQuantityAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is SalesViewModel salesViewModel)
        {
            if (salesViewModel.SelectedProductId is int productId)
            {
                // resolve service from DI
                if (validationContext.GetService(typeof(IViewSelectedProduct)) is IViewSelectedProduct getProductByIdUseCase)
                {
                    var product = getProductByIdUseCase.Execute(productId);

                    if (product != null)
                    {
                        if (product.Quantity < salesViewModel.QuantityToSell)
                        {
                            return new ValidationResult($"{product.Name} only has {product.Quantity} left. It is not enough.");
                        }
                    }
                    else
                    {
                        return new ValidationResult("The selected product doesn't exist.");
                    }
                }
                else
                {
                    return new ValidationResult("Unable to validate product because service is not available.");
                }
            }
            else
            {
                return new ValidationResult("Product must be selected.");
            }
        }

        return ValidationResult.Success;
    }
}
