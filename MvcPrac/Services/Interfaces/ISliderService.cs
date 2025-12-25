using MvcPrac.ViewModels.Slider;

namespace MvcPrac.Services.Interfaces
{
    public interface ISliderService
    {
        Task<IEnumerable<SliderUIVM>> GetAllAsync();
    }
}
