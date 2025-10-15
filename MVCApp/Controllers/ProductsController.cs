using CoreBusiness.Model;
using Microsoft.AspNetCore.Mvc;
using MVCApp.ViewModels;
using UseCases.Interface.category;
using UseCases.Interface.Products;

namespace MVCApp.Controllers;

//[Authorize(Policy = "Inventory")]
public class ProductsController(
                IAddProduct addProductUseCases,
                IDeleteProduct deleteProductUseCase,
                IEditProduct editProductUseCase,
                IViewProducts viewProductsUseCase,
                IViewSelectedProduct viewSelectedProductUseCase,
                IViewCategories viewCategoriesUseCases) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var products = viewProductsUseCase.Execute(loadCategory: true);

        return View(products);
    }

    // get add products logic --------

    [HttpGet]
    public IActionResult Add()
    {
        ViewBag.Action = "add";

        var productViewModel = new ProductViewModel
        {
            Categories = viewCategoriesUseCases.Execute()
        };

        return View(productViewModel);
    }

    // post add products logic --------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(ProductViewModel productViewModel)
    {
        if (ModelState.IsValid)
        {
            addProductUseCases.Execute(productViewModel.Product);

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Action = "add";

        productViewModel.Categories = viewCategoriesUseCases.Execute();

        return View(productViewModel);
    }

    // get edit products logic --------

    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        ViewBag.Action = "edit";

        var productViewModel = new ProductViewModel
        {
            Product = viewSelectedProductUseCase.Execute(id) ?? new Product(),
            Categories = viewCategoriesUseCases.Execute()
        };

        return View(productViewModel);
    }

    // post edit products logic --------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(ProductViewModel productViewModel)
    {
        if (ModelState.IsValid)
        {
            editProductUseCase.Execute(productViewModel.Product.ProductId, productViewModel.Product);

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Action = "edit";

        productViewModel.Categories = viewCategoriesUseCases.Execute();

        return View(productViewModel);
    }

    // delete products --------

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        deleteProductUseCase.Execute(id);

        return RedirectToAction(nameof(Index));
    }
}
