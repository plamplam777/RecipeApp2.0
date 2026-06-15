using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeApp.Data.Models
{
    public class Ingredient
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        public double CaloriesPer100g { get; set; }
        [Required]
        [StringLength(20)]
        public string AllergenType { get; set; } 
        [Required]
        public bool IsVegetarian { get; set; }
        public List<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}
