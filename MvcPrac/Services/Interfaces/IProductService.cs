using MvcPrac.ViewModels.Product;

namespace MvcPrac.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductsPageUIVM> GetProductsForHomeAsync();
    }
}
