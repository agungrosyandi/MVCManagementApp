using CoreBusiness.DTO.Categories;
using CoreBusiness.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCApp.Helper;
using UseCases.Interface.category;

namespace MVCApp.Controllers;

//[Authorize(Policy = "Inventory")]
public class CategoriesController(
                   IViewCategories viewCategories,
                   IViewSelectedCategory viewSelectedCategory,
                   IEditCategory editCategory,
                   IAddCategory addCategory,
                   IDeleteCategory deleteCategory) : Controller
{
    // index view --------------------------------------s

    [HttpGet]
    public IActionResult Index()
    {
        var categories = viewCategories.Execute();

        IEnumerable<GetCategoryDto> dtoList = categories.Select(c => new GetCategoryDto
        {
            CategoryId = c.CategoryId,
            Name = c.Name,
            Description = c.Description
        });

        return View(dtoList);
    }

    // EDIT ---------------------------------------------------

    [HttpGet]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S6967")]
    public IActionResult Edit(int? id)

    {
        if (id is null)
        {
            return BadRequest();
        }

        var category = viewSelectedCategory.Execute(id.Value);

        if (category is null)
        {
            return NotFound();
        }

        ViewBag.Action = "edit";

        var dto = new UpdateCategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description
        };

        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(UpdateCategoryDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var category = new Category
        {
            CategoryId = dto.CategoryId,
            Name = dto.Name,
            Description = dto.Description
        };

        editCategory.Execute(category.CategoryId, category);

        return RedirectToAction("Index", "Categories");
    }

    // ADD ---------------------------------------------------

    [HttpGet]
    public IActionResult Add()
    {
        ViewBag.Action = "add";

        return View(new CreateCategoryDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(CreateCategoryDto dto)
    {
        if (ModelState.IsValid)
        {
            var category = new Category
            {
                Name = dto.Name,
                Description = dto.Description
            };

            addCategory.Execute(category);
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Action = "add";

        return View(dto);
    }

    // POST DELETE MVC ----------------------------------------------------

    [HttpPost]
    [ValidateAntiForgeryToken]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Minor Code Smell", "S6967")]
    public IActionResult Delete(int categoryId)
    {
        try
        {
            deleteCategory.Execute(categoryId);

            return RedirectToAction("Index", "Categories");
        }
        catch
        {
            return RedirectToAction("Index", "Categories");
        }
    }
}
