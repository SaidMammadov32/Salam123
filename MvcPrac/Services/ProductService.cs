using Microsoft.EntityFrameworkCore;
using MvcPrac.Data;
using MvcPrac.Services.Interfaces;
using MvcPrac.ViewModels.Fruits;
using MvcPrac.ViewModels.Product;

namespace MvcPrac.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductsPageUIVM> GetProductsForHomeAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.Products)
                    .ThenInclude(p => p.ProductImages)
                .Select(c => new CategoryUIVM
                {
                    Id = c.Id,
                    Name = c.Name,
                    Products = c.Products.Select(p => new ProductUIVM
                    {
                        Id = p.Id,
                        Title = p.Title,
                        Description = p.Description,
                        Price = p.Price,
                        MainImage = p.ProductImages
                            .FirstOrDefault(x => x.IsMain).Image
                    }).ToList()
                }).ToListAsync();

            return new ProductsPageUIVM
            {
                Categories = categories,
                AllProducts = categories.SelectMany(c => c.Products).ToList()
            };
        }
    }
}
