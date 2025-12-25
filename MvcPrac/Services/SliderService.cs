using Microsoft.EntityFrameworkCore;
using MvcPrac.Data;
using MvcPrac.Services.Interfaces;
using MvcPrac.ViewModels.Slider;

namespace MvcPrac.Services
{
    public class SliderService : ISliderService
    {
        private readonly AppDbContext _context;
        public SliderService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SliderUIVM>> GetAllAsync()
        {
            var sliders = await _context.Sliders.Select(a => new SliderUIVM
            {
                Title = a.Title,
                Image = a.Image
            }
            ).ToListAsync();
            return sliders;
        }
    }
}
