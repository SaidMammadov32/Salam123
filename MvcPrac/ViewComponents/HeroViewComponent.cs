using Microsoft.AspNetCore.Mvc;
using MvcPrac.Services.Interfaces;
using MvcPrac.ViewModels.Slider;

namespace MvcPrac.ViewComponents
{
    public class HeroViewComponent : ViewComponent
    {
        private readonly ISliderInfoService sliderInfoService;
        private readonly ISliderService sliderService;

        public HeroViewComponent(ISliderInfoService sliderInfoService, ISliderService sliderService)
        {
            this.sliderService = sliderService;
            this.sliderInfoService = sliderInfoService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sliderInfos = await sliderInfoService.GetAllAsync();
            var sliders = await sliderService.GetAllAsync();

            SliderVMVC sliderVMVC = new()
            {
                SliderInfo = sliderInfos,
                Sliders = sliders
            };
            return View(sliderVMVC);
        }
    }
    public class SliderVMVC
    {
        public SliderInfoUIVM SliderInfo {get; set;}
        public IEnumerable<SliderUIVM> Sliders { get; set;}
    }
}
