using CoreBusiness.Model;

namespace UseCases.Interface.category;

public interface IViewCategories
{
    IEnumerable<Category> Execute();
}
