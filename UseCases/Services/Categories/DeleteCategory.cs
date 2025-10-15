using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;

namespace UseCases.Services.Categories;

public sealed class DeleteCategory(ICategoryRepository categoryRepository) : IDeleteCategory
{
    public void Execute(int categoryId)
    {
        categoryRepository.DeleteCategory(categoryId);
    }
}
