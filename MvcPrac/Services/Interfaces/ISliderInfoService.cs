using MvcPrac.ViewModels.Slider;

namespace MvcPrac.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<SliderInfoUIVM> GetAllAsync();
    }
}
