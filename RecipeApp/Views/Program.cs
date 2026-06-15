using RecipeApp.Controllers;
using RecipeApp.Data;
using RecipeApp.Data.Models;

namespace RecipeApp.Views
{
    public class Program
    {
        static void Main(string[] args)
        {
            using (MyContext context = new MyContext())
            {
                context.Database.EnsureCreated();
                CategoryController categoryController = new CategoryController(context);
                RecipeController recipeController = new RecipeController(context);
                if (!categoryController.GetAll().Any())
                {
                    categoryController.Add(new Category { Name = "Десерти", Description = "Сладки изкушения", DifficultyLevel = "Средно" });
                    categoryController.Add(new Category { Name = "Супи", Description = "Топли предястия", DifficultyLevel = "Лесно" });
                }
                while (true)
                {
                    Console.Clear();
                    Console.WriteLine("=== КНИГА ЗА ГОТВАРСКИ РЕЦЕПТИ ===");
                    Console.WriteLine("1. Извеждане на всички рецепти");
                    Console.WriteLine("2. Добавяне на нова рецепта");
                    Console.WriteLine("3. Обновяне на рецепта");
                    Console.WriteLine("4. Изтриване на рецепта");
                    Console.WriteLine("5. Изход");
                    Console.Write("Изберете опция (1-5): ");
                    string choice = Console.ReadLine();
                    if (choice == "1")
                    {
                        Console.Clear();
                        var recipes = recipeController.GetAll();
                        Console.WriteLine("--- СПИСЪК С РЕЦЕПТИ ---");
                        foreach (var r in recipes)
                        {
                            Console.WriteLine($"ID: {r.Id} | Име: {r.Title} | Време: {r.PreparationTimeMinutes} мин. | Категория: {r.Category?.Name}");
                        }
                        Console.WriteLine("\nНатиснете бутон за връщане...");
                        Console.ReadKey();
                    }
                    else if (choice == "2")
                    {
                        Console.Clear();
                        Console.WriteLine("--- ДОБАВЯНЕ НА РЕЦЕПТА ---");

                        Console.Write("Заглавие: ");
                        string title = Console.ReadLine();

                        Console.Write("Време за приготвяне (минути): ");
                        int time = int.Parse(Console.ReadLine());

                        Console.Write("Инструкции: ");
                        string inst = Console.ReadLine();

                        Console.Write("Порции: ");
                        int portions = int.Parse(Console.ReadLine());

                        // Показваме наличните категории
                        var categories = categoryController.GetAll();
                        Console.WriteLine("Налични категории:");
                        foreach (var c in categories) Console.WriteLine($"[{c.Id}] {c.Name}");

                        Console.Write("Изберете ID на категория: ");
                        int catId = int.Parse(Console.ReadLine());

                        Recipe newRecipe = new Recipe
                        {
                            Title = title,
                            PreparationTimeMinutes = time,
                            Instructions = inst,
                            Portions = portions,
                            CategoryId = catId
                        };

                        recipeController.Add(newRecipe);
                        Console.WriteLine("Рецептата е добавена успешно!");
                        Thread.Sleep(1500);
                    }
                    else if (choice == "3")
                    {
                        Console.Clear();
                        Console.Write("Въведете ID на рецептата, която искате да промените: ");
                        int id = int.Parse(Console.ReadLine());

                        var recipe = recipeController.GetById(id);
                        if (recipe != null)
                        {
                            Console.Write($"Ново заглавие ({recipe.Title}): ");
                            recipe.Title = Console.ReadLine();

                            Console.Write($"Ново време за приготвяне ({recipe.PreparationTimeMinutes}): ");
                            recipe.PreparationTimeMinutes = int.Parse(Console.ReadLine());

                            recipeController.Update(recipe);
                            Console.WriteLine("Рецептата е обновена!");
                        }
                        else
                        {
                            Console.WriteLine("Не е намерена рецепта с това ID.");
                        }
                        Thread.Sleep(1500);
                    }
                    else if (choice == "4")
                    {
                        Console.Clear();
                        Console.Write("Въведете ID на рецептата за изтриване: ");
                        int id = int.Parse(Console.ReadLine());

                        recipeController.Delete(id);
                        Console.WriteLine("Операцията приключи.");
                        Thread.Sleep(1500);
                    }
                    else if (choice == "5")
                    {
                        break;
                    }
                }
            }
        }
    }
}
