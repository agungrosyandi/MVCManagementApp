using CoreBusiness.Model;

namespace UseCases.Interface.DataStorePluginInterface;

public interface IProductsRepository
{
    //add product

    void AddProduct(Product product);

    //get product

    IEnumerable<Product> GetProducts(bool loadCategory = false);

    //get product by id

    Product? GetProductsById(int productId, bool loadCategory = false);

    //update product

    void UpdateProducts(int productId, Product product);

    //delete product

    void DeleteProducts(int productId);

    //get product by category id

    IEnumerable<Product> GetProductByCategoryId(int categoryId);
}
