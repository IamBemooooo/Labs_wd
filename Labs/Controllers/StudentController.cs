using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Labs.Models;

namespace Labs.Controllers
{
    public class StudentController : Controller
    {
        private readonly IWebHostEnvironment _env;
        //static: dữ liệu tồn tại xuyên suốt vòng đời ứng dụng, không bị reset mỗi request
        //(constructor chạy lại mỗi request nhưng field initializer của static field chỉ chạy 1 lần)
        private static List<Student> listStudents = new List<Student>()
        {
            new Student() { Id = 101, Name = "Hải Nam", Branch = Branch.IT,
                Gender = Gender.Male, IsRegular=true,
                Address = "A1-2018", Email = "nam@g.com" },
            new Student() { Id = 102, Name = "Minh Tú", Branch = Branch.BE,
                Gender = Gender.Female, IsRegular=true,
                Address = "A1-2019", Email = "tu@g.com" },
            new Student() { Id = 103, Name = "Hoàng Phong", Branch = Branch.CE,
                Gender = Gender.Male, IsRegular=false,
                Address = "A1-2020", Email = "phong@g.com" },
            new Student() { Id = 104, Name = "Xuân Mai", Branch = Branch.EE,
                Gender = Gender.Female, IsRegular = false,
                Address = "A1-2021", Email = "mai@g.com" }
        };
        public StudentController(IWebHostEnvironment env)
        {
            _env = env;
        }
        //Cấu hình route: Student/Index -> Admin/Student/List
        [Route("Admin/Student/List", Name = "StudentList")]
        public IActionResult Index()
        {
            //Trả về View Index.cshtml cùng Model là danh sách sv listStudents
            return View(listStudents);
        }

        //Cấu hình route: Student/Create -> Admin/Student/Add
        [HttpGet]
        [Route("Admin/Student/Add", Name = "StudentAdd")]
        public IActionResult Create()
        {
            //lấy danh sách các giá trị Gender để hiển thị radio button trên form
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            //lấy danh sách các giá trị Branch để hiển thị select-option trên form
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem { Text = "IT", Value = "1" },
                new SelectListItem { Text = "BE", Value = "2" },
                new SelectListItem { Text = "CE", Value = "3" },
                new SelectListItem { Text = "EE", Value = "4" }
            };
            return View();
        }
        [HttpPost]
        [Route("Admin/Student/Add")]
        public IActionResult Create(Student s, IFormFile? avatarImage)
        {
            if (ModelState.IsValid)
            {
                s.Id = listStudents.Last<Student>().Id + 1;
                //Nếu người dùng có chọn ảnh đại diện thì lưu vào wwwroot/uploads/avatars
                if (avatarImage != null && avatarImage.Length > 0)
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "avatars");
                    Directory.CreateDirectory(uploadsFolder);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(avatarImage.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        avatarImage.CopyTo(stream);
                    }
                    s.AvatarUrl = "/uploads/avatars/" + fileName;
                }
                listStudents.Add(s);
                return View("Index", listStudents);
            }
            //Dữ liệu không hợp lệ: nạp lại ViewBag cho dropdown/radio rồi trả về form kèm lỗi
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem { Text = "IT", Value = "1" },
                new SelectListItem { Text = "BE", Value = "2" },
                new SelectListItem { Text = "CE", Value = "3" },
                new SelectListItem { Text = "EE", Value = "4" }
            };
            return View(s);
        }
    }
}
