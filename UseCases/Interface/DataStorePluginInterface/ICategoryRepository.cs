using CoreBusiness.Model;

namespace UseCases.Interface.DataStorePluginInterface;

public interface ICategoryRepository
{
    void AddCategory(Category category);

    void DeleteCategory(int categoryId);

    IEnumerable<Category> GetCategory();

    Category? GetCategoryById(int categoryId);

    void UpdateCategory(int catagoryId, Category category);
}
