using Microsoft.AspNetCore.Mvc;
using MvcPrac.Services.Interfaces;

namespace MvcPrac.Components
{
    public class FruitViewComponent : ViewComponent
    {
        private readonly IProductService _productService;

        public FruitViewComponent(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _productService.GetProductsForHomeAsync();
            return View(model);
        }
    }
}