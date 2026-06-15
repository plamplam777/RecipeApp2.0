using Microsoft.EntityFrameworkCore;
using RecipeApp.Controllers;
using RecipeApp.Data;
using RecipeApp.Data.Models;

namespace RecipeApp.Test
{
    public class Tests
    {
        [TestFixture]
        public class CategoryTests
        {
            private MyContext context;
            private CategoryController controller;
            [SetUp]
            public void Setup()
            {
                var options = new DbContextOptionsBuilder<MyContext>()
                    .UseInMemoryDatabase(databaseName: "RecipeTestDB")
                    .Options;

                context = new MyContext(options);
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
                var category = new Category
                {
                    Id = 1,
                    Name = "Тест Десерти",
                    Description = "Сладки неща",
                    DifficultyLevel = "Лесно"
                };

                context.Categories.Add(category);
                context.SaveChanges();

                controller = new CategoryController(context);
            }
            [Test]
            public void GetAll_ReturnsCorrectCount()
            {
                var result = controller.GetAll();
                Assert.AreEqual(1, result.Count);
                Assert.AreEqual("Тест Десерти", result[0].Name);
            }
            [Test]
            public void GetById_ValidId_ReturnsCategory()
            {
                var res = controller.GetById(1);
                Assert.IsNotNull(res);
                Assert.AreEqual("Лесно", res.DifficultyLevel);
            }
            [Test]
            public void Add_AddsSuccessfully()
            {
                Category newCat = new Category { Id = 2, Name = "Тест Салати", Description = "Свежо", DifficultyLevel = "Лесно" };
                controller.Add(newCat);

                var added = context.Categories.FirstOrDefault(c => c.Id == 2);
                Assert.IsNotNull(added);
                Assert.AreEqual("Тест Салати", added.Name);
            }
            [Test]
            public void Update_ModifiesDataSuccessfully()
            {
                var target = controller.GetById(1);
                target.Name = "Променено име";

                controller.Update(target);

                var updated = context.Categories.Find(1);
                Assert.AreEqual("Променено име", updated.Name);
            }
            [Test]
            public void Delete_RemovesCategory()
            {
                controller.Delete(1);
                var deleted = context.Categories.Find(1);
                Assert.IsNull(deleted);
            }
        }
    }
}