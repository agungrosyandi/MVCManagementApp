using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;

namespace Plugin.DataStore.InMemory;

public class CategoriesInMemoryRepository : ICategoryRepository
{
    private readonly List<Category> _CategoriesMap = new List<Category>()
    {
        new Category { CategoryId = 1, Name = "Beverage", Description = "Wine is sunlight, held together by water" },
        new Category { CategoryId = 2, Name = "Bakery", Description = "Baking is love made edible." },
        new Category { CategoryId = 3, Name = "Meat", Description = "Delicious" }
    };

    // ADD CATEGORY ------------------------------------

    public void AddCategory(Category category)
    {
        var maxId = _CategoriesMap.Max(x => x.CategoryId);

        category.CategoryId = maxId + 1;

        _CategoriesMap.Add(category);
    }

    // GET CATEGORY ------------------------------------

    public IEnumerable<Category> GetCategory() => _CategoriesMap;

    // GET CATEGORY BY ID ------------------------------------

    public Category? GetCategoryById(int categoryId)
    {
        var category = _CategoriesMap.FirstOrDefault(x => x.CategoryId == categoryId);

        if (category is not null)
        {
            return new Category
            {
                CategoryId = category.CategoryId,
                Name = category.Name,
                Description = category.Description,
            };
        }

        return null;
    }

    // UPDATE CATEGORY ------------------------------------

    public void UpdateCategory(int catagoryId, Category category)
    {
        if (catagoryId != category.CategoryId)
        {
            return;
        }

        var categoryToUpdate = _CategoriesMap.FirstOrDefault(x => x.CategoryId == catagoryId);

        if (categoryToUpdate is not null)
        {
            categoryToUpdate.Name = category.Name;
            categoryToUpdate.Description = category.Description;
        }
    }

    //DELETE CATEGORY ------------------------------------

    public void DeleteCategory(int categoryId)
    {
        var category = _CategoriesMap.FirstOrDefault(x => x.CategoryId == categoryId);

        if (category is not null)
        {
            _CategoriesMap.Remove(category);
        }
    }
}
