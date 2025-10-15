using CoreBusiness.Model;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;

namespace UseCases.Services.Categories;

public sealed class ViewCategories(ICategoryRepository categoryRepository) : IViewCategories
{
    public IEnumerable<Category> Execute()
    {
        return categoryRepository.GetCategory();
    }
}
