using Microsoft.EntityFrameworkCore;
using RecipeApp.Data;
using RecipeApp.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeApp.Controllers
{
    public class RecipeController
    {
        private MyContext context;
        public RecipeController(MyContext _context)
        {
            context = _context;
        }
        public void Add(Recipe recipe)
        {
            context.Recipes.Add(recipe);
            context.SaveChanges();
        }
        public List<Recipe> GetAll()
        {
            return context.Recipes.Include(r => r.Category).ToList();
        }
        public Recipe GetById(int id)
        {
            return context.Recipes.Include(r => r.Category).FirstOrDefault(r => r.Id == id);
        }
        public void Update(Recipe newRecipe)
        {
            var currentRecipe = context.Recipes.Find(newRecipe.Id);
            if (currentRecipe != null)
            {
                context.Entry(currentRecipe).CurrentValues.SetValues(newRecipe);
                context.SaveChanges();
            }
        }
        public void Delete(int id)
        {
            var recipe = context.Recipes.Find(id);
            if (recipe != null)
            {
                context.Recipes.Remove(recipe);
                context.SaveChanges();
            }
        }
    }
}
