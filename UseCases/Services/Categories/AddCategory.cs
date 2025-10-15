using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;

namespace UseCases.Services.Categories;

public sealed class AddCategory(ICategoryRepository categoryRepository) : IAddCategory
{
    public void Execute(Category category)
    {
        categoryRepository.AddCategory(category);
    }
}
