using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using Microsoft.EntityFrameworkCore;
using Plugin.Datastore.SQL.Database;
using UseCases.Interface.DataStorePluginInterface;

namespace Plugin.Datastore.SQL;

public class ProductsSqlRepository : IProductsRepository
{
    private readonly AppDbContext db;

    public ProductsSqlRepository(AppDbContext db)
    {
        this.db = db;
    }

    public void AddProduct(Product product)
    {
        db.Products.Add(product);
        db.SaveChanges();
    }

    public void DeleteProducts(int productId)
    {
        var product = db.Products.Find(productId);

        if (product is null)
        {
            return;
        }

        db.Products.Remove(product);
        db.SaveChanges();
    }

    public IEnumerable<Product> GetProductByCategoryId(int categoryId)
    {
        return db.Products.Where(x => x.CategoryId == categoryId).ToList();
    }

    public IEnumerable<Product> GetProducts(bool loadCategory = false)
    {
        if (loadCategory)
        {
            return db.Products
                .Include(x => x.Category)
                .OrderBy(x => x.CategoryId)
                .ToList();
        }
        else
        {
            return db.Products.OrderBy(x => x.CategoryId).ToList();
        }
    }

    public Product? GetProductsById(int productId, bool loadCategory = false)
    {
        if (loadCategory)
        {
            return db.Products
                .Include(x => x.Category)
                .FirstOrDefault(x => x.ProductId == productId);
        }
        else
        {
            return db.Products.FirstOrDefault(x => x.ProductId == productId);
        }
    }

    public void UpdateProducts(int productId, Product product)
    {
        if (productId != product.ProductId)
        {
            return;
        }

        var prod = db.Products.Find(productId);

        if (prod is null)
        {
            return;
        }

        prod.CategoryId = product.CategoryId;
        prod.Name = product.Name;
        prod.Price = product.Price;
        prod.Quantity = product.Quantity;

        db.SaveChanges();
    }
}
