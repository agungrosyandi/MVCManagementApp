using CoreBusiness.Model;

namespace UseCases.Interface.category;

public interface IEditCategory
{
    void Execute(int catagoryId, Category category);
}
