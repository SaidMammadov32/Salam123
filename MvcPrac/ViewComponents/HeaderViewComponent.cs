using Microsoft.AspNetCore.Mvc;
using MvcPrac.Services.Interfaces;

namespace MvcPrac.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly ILayoutService _layoutService;
        public HeaderViewComponent(ILayoutService layoutService)
        {
            _layoutService = layoutService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var settings = await _layoutService.GetAllSettingsAsync();

            return View(settings);
        }
    }
}
