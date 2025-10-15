using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using UseCases.Interface.category;
using UseCases.Interface.DataStorePluginInterface;

namespace UseCases.Services.Categories;

public sealed class EditCategory(ICategoryRepository categoryRepository) : IEditCategory
{
    public void Execute(int catagoryId, Category category)
    {
        categoryRepository.UpdateCategory(catagoryId, category);
    }
}
