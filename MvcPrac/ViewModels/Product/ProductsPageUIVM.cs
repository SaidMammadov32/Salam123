using MvcPrac.ViewModels.Fruits;

namespace MvcPrac.ViewModels.Product
{
    public class ProductsPageUIVM
    {
        public List<CategoryUIVM> Categories { get; set; }
        public List<ProductUIVM> AllProducts { get; set; }
    }
}
