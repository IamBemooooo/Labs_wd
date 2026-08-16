using Microsoft.AspNetCore.Mvc;
using Labs.Models;

namespace Labs.ViewComponents
{
    public class RenderViewComponent : ViewComponent
    {
        private List<MenuItem> MenuItems = new List<MenuItem>();
        public RenderViewComponent()
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem() {Id=1, Name="Branches", Link="#"},
                new MenuItem() {Id=2, Name="Students", Link="/Admin/Student/List"},
                new MenuItem() {Id=3, Name="Subjects", Link="#"},
                new MenuItem() {Id=4, Name="Courses", Link="#"},
                new MenuItem() {Id=5, Name="Learners", Link="/Learner/Index"}
            };
        }
        public Task<IViewComponentResult> InvokeAsync()
        {
            return Task.FromResult<IViewComponentResult>(View("RenderLeftMenu", MenuItems));
        }
    }
}
