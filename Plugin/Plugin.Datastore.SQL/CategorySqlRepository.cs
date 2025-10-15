using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using Plugin.Datastore.SQL.Database;
using UseCases.Interface.DataStorePluginInterface;

namespace Plugin.Datastore.SQL;

public class CategorySqlRepository(AppDbContext db) : ICategoryRepository
{
    public void AddCategory(Category category)
    {
        db.Categories.Add(category);
        db.SaveChanges();
    }

    public void DeleteCategory(int categoryId)
    {
        var category = db.Categories.Find(categoryId);

        if (category is null)
        {
            return;
        }

        db.Categories.Remove(category);
        db.SaveChanges();
    }

    public IEnumerable<Category> GetCategory()
    {
        return db.Categories.ToList();
    }

    public Category? GetCategoryById(int categoryId)
    {
        return db.Categories.Find(categoryId);
    }

    public void UpdateCategory(int catagoryId, Category category)
    {
        if (catagoryId != category.CategoryId)
        {
            return;
        }

        var cat = db.Categories.Find(catagoryId);

        if (cat is null)
        {
            return;
        }

        cat.Name = category.Name;
        cat.Description = category.Description;

        db.SaveChanges();
    }
}
