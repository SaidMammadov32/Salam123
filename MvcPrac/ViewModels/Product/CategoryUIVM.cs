namespace MvcPrac.ViewModels.Fruits
{
    public class CategoryUIVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<ProductUIVM> Products { get; set; }
    }
}
