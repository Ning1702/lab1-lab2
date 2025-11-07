using Microsoft.AspNetCore.Mvc;
using thuchanh1.Models;

namespace thuchanh1.ViewComponents
{
    public class RenderViewComponent : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var menuItems = new List<MenuItem>
            {
                new MenuItem { Id = 1, Name = "Dashboard", Link = "/" },
                new MenuItem { Id = 2, Name = "Branches", Link = "/Branches/List" },
                new MenuItem { Id = 3, Name = "Students", Link = "/Student/Index" },
                new MenuItem { Id = 4, Name = "Subjects", Link = "/Subjects/List" },
                new MenuItem { Id = 5, Name = "Courses", Link = "/Courses/List" }
            };

            return View(menuItems);
        }
    }
}
