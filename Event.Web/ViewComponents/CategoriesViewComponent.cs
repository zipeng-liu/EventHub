using Event.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Event.Web.ViewComponents
{
    public class CategoriesViewComponent : ViewComponent
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoriesViewComponent(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(int? selectedCategoryId = null)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.SelectedCategoryId = selectedCategoryId;
            return View(categories);
        }
    }
}