using CoreBusiness.Model;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;

namespace UseCases.Services.Categories;

public sealed class ViewSelectedCategory(ICategoryRepository categoryRepository) : IViewSelectedCategory
{
    public Category? Execute(int categoryId)
    {
        return categoryRepository.GetCategoryById(categoryId);
    }
}
