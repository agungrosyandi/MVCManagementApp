using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCApp.ViewModels;
using UseCases.Interface.category;
using UseCases.Interface.Products;

namespace MVCApp.Controllers;

//[Authorize(Policy = "Cashiers")]
public class SalesController(
                IViewCategories viewCategoriesUseCases,
                IViewSelectedProduct viewSelectedProductUseCase,
                ISellProduct sellProductUseCase,
                IViewProductsInCategory viewProductsInCategoryUseCase) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var salesViewModel = new SalesViewModel
        {
            Categories = viewCategoriesUseCases.Execute()
        };

        return View(salesViewModel);
    }

    [HttpGet]
    // Sonar rule S6967 doesn't apply here since productId is a simple route param
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S6967")]
    public IActionResult SellProductsPartial(int productId)
    {
        var product = viewSelectedProductUseCase.Execute(productId);

        return PartialView("_SellProductsPartial", product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Sell(SalesViewModel salesViewModel)
    {
        // Sell product -------

        if (ModelState.IsValid && salesViewModel.SelectedProductId.HasValue)
        {
            int productId = salesViewModel.SelectedProductId.Value;

            sellProductUseCase.Execute(
                "Cashier1",
                productId,
                salesViewModel.QuantityToSell);
        }

        var product = salesViewModel.SelectedProductId.HasValue
                      ? viewSelectedProductUseCase.Execute(salesViewModel.SelectedProductId.Value)
                      : null;

        salesViewModel.SelectedCategoryId = (product?.CategoryId == null) ? 0 : product.CategoryId.Value;

        salesViewModel.Categories = viewCategoriesUseCases.Execute();

        return View("Index", salesViewModel);
    }

    [HttpGet]
    // Sonar rule S6967 doesn't apply here since productId is a simple route param
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S6967")]
    public IActionResult ProductsByCategoryPartial(int categoryId)
    {
        var products = viewProductsInCategoryUseCase.Execute(categoryId);

        return PartialView("_ProductsPartialView", products);
    }
}
