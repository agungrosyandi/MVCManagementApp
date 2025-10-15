using CoreBusiness.Model;

namespace UseCases.Interface.category;

public interface IViewSelectedCategory
{
    Category? Execute(int categoryId);
}
