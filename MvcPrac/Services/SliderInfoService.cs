using Microsoft.EntityFrameworkCore;
using MvcPrac.Data;
using MvcPrac.Services.Interfaces;
using MvcPrac.ViewModels.Slider;

namespace MvcPrac.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly AppDbContext _context;
        public SliderInfoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<SliderInfoUIVM> GetAllAsync()
        {
            var sliderInfo = await _context.SliderInfo.Select(f => new SliderInfoUIVM
            {
                Title = f.Title,
                Description = f.Description
            }).FirstOrDefaultAsync();
            return sliderInfo;
        }
    }
}
