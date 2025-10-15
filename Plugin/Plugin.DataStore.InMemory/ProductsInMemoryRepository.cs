using CoreBusiness.Model;
using UseCases.Interface.DataStorePluginInterface;

namespace Plugin.DataStore.InMemory;

public class ProductsInMemoryRepository(ICategoryRepository categoryRepository) : IProductsRepository
{
    private List<Product> _Products = new List<Product>()
    {
        new Product { ProductId = 1, CategoryId = 1, Name = "Iced Tea", Quantity = 1, Price = 5000 },
        new Product { ProductId = 2, CategoryId = 1, Name = "Canada Dry", Quantity = 4, Price = 10000  },
        new Product { ProductId = 3, CategoryId = 2, Name = "White Bread", Quantity = 10, Price = 20000 }
    };

    // add product ------------------------------------

    public void AddProduct(Product product)
    {
        _Products ??= new List<Product>();

        if (_Products.Count == 0)
        {
            product.ProductId = 1;

            _Products.Add(product);

            return;
        }

        product.ProductId = _Products.Max(x => x.ProductId) + 1;

        _Products.Add(product);
    }

    // product ------------------------------------

    public IEnumerable<Product> GetProducts(bool loadCategory = false)
    {
        if (!loadCategory)
        {
            return _Products;
        }

        if (_Products is not null && _Products.Count > 0)
        {
            _Products.ForEach(x =>
            {
                if (x.CategoryId.HasValue)
                {
                    x.Category = categoryRepository.GetCategoryById(x.CategoryId.Value);
                }
            });
        }

        return _Products ?? new List<Product>();
    }

    // product by id ------------------------------------

    public Product? GetProductsById(int productId, bool loadCategory = false)
    {
        var product = _Products.FirstOrDefault(x => x.ProductId == productId);

        if (product is not null)
        {
            var prod = new Product
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Quantity = product.Quantity,
                Price = product.Price,
                CategoryId = product.CategoryId,
            };

            if (loadCategory && prod.CategoryId.HasValue)
            {
                prod.Category = categoryRepository.GetCategoryById(prod.CategoryId.Value);
            }

            return prod;
        }

        return null;
    }

    //update product ------------------------------------

    public void UpdateProducts(int productId, Product product)
    {
        if (productId != product.ProductId)
        {
            return;
        }

        var productToUpdate = _Products.FirstOrDefault(x => x.ProductId == productId);

        if (productToUpdate != null)
        {
            productToUpdate.Name = product.Name;
            productToUpdate.Quantity = product.Quantity;
            productToUpdate.Price = product.Price;
            productToUpdate.CategoryId = product.CategoryId;
        }
    }

    //delete product ------------------------------------

    public void DeleteProducts(int productId)
    {
        var product = _Products.FirstOrDefault(x => x.ProductId == productId);

        if (product != null)
        {
            _Products.Remove(product);
        }
    }

    // partial product by category ID ------------------------------------

    public IEnumerable<Product> GetProductByCategoryId(int categoryId)
    {
        var products = _Products.Where(x => x.CategoryId == categoryId);

        return products != null ? products.ToList() : new List<Product>();
    }
}
