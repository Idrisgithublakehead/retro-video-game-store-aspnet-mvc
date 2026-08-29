using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RetroVideoGameStore.Controllers;
using RetroVideoGameStore.Data;
using RetroVideoGameStore.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RetroVideoGameStore.Tests
{
    [TestClass]
    public class ProductsControllerTests
    {
        private ApplicationDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDb")
                .Options;

            var context = new ApplicationDbContext(options);

            var category = new Category
            {
                Id = 1,
                Name = "Action"
            };

            context.Categories.Add(category);

            context.Products.AddRange(
                new Product { Id = 1, Name = "Zelda", Price = 50, CategoryId = 1, Category = category },
                new Product { Id = 2, Name = "Mario", Price = 40, CategoryId = 1, Category = category },
                new Product { Id = 3, Name = "Contra", Price = 30, CategoryId = 1, Category = category }
            );

            context.SaveChanges();
            return context;
        }

        [TestMethod]
        public async Task Index_Returns_Products_In_Order()
        {
            var context = GetDbContext();
            var controller = new ProductsController(context);

            var result = await controller.Index();

            var viewResult = result as ViewResult;
            Assert.IsNotNull(viewResult);

            var model = viewResult.Model as List<Product>;
            Assert.IsNotNull(model);

            Assert.AreEqual(3, model.Count);

            Assert.AreEqual("Contra", model[0].Name);
            Assert.AreEqual("Mario", model[1].Name);
            Assert.AreEqual("Zelda", model[2].Name);
        }
    }
}