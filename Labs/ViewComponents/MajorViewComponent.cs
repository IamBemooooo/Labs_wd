using Microsoft.AspNetCore.Mvc;
using Labs.Data;
using Labs.Models;

namespace Labs.ViewComponents
{
    public class MajorViewComponent : ViewComponent
    {
        SchoolContext db;
        List<Major> majors;
        public MajorViewComponent(SchoolContext _context)
        {
            db = _context;
            majors = db.Majors.ToList();
        }
        public Task<IViewComponentResult> InvokeAsync()
        {
            return Task.FromResult<IViewComponentResult>(View("RenderMajor", majors));
        }
    }
}
