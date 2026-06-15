using RecipeApp.Data;
using RecipeApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeApp.Controllers
{
    public class CategoryController
    {
        private MyContext context;
        public CategoryController(MyContext _context)
        {
            context = _context;
        }
        // CREATE
        public void Add(Category category)
        {
            context.Categories.Add(category);
            context.SaveChanges();
        }
        // READ ALL
        public List<Category> GetAll()
        {
            return context.Categories.ToList();
        }
        // READ BY ID
        public Category GetById(int id)
        {
            return context.Categories.Find(id);
        }
        // UPDATE
        public void Update(Category newCategory)
        {
            var currentCategory = context.Categories.Find(newCategory.Id);
            if (currentCategory != null)
            {
                context.Entry(currentCategory).CurrentValues.SetValues(newCategory);
                context.SaveChanges();
            }
        }
        // DELETE
        public void Delete(int id)
        {
            var category = context.Categories.Find(id);
            if (category != null)
            {
                context.Categories.Remove(category);
                context.SaveChanges();
            }
        }
    }
}
