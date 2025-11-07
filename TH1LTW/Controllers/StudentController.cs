using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TH1LTW;
using TH1LTW.Models;

namespace TH1LTW

{
    [Route("Admin/Student")]
    public class StudentController : Controller
    {
        private List<Student> listStudents = new List<Student>();
        private readonly IWebHostEnvironment _webHostEnvironment;
        public StudentController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
            //Tạo danh sách sinh viên với 4 dữ liệu mẫu
            listStudents = new List<Student>()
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
        }
        [Route("List")]
        public IActionResult Index()
        {
            //Trả về View Index.cshtml cùng Model là danh sách sv listStudents
            return View(listStudents);
        }
        [HttpGet]
        [Route("Add", Name = "CreateStudentPage")]
        public IActionResult Create()
        {
            //Lấy danh sách các giá trị Gender để hiển thị radio button trên form
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            //Lấy danh sách các giá trị Branch để hiển thị select-option trên form
            //Để hiển thị select-option trên View cần dùng List<SelectListItem>
            ViewBag.AllBranches = new List<SelectListItem>()
    {
        new SelectListItem { Text = "IT", Value = "1" },
        new SelectListItem { Text = "BE", Value = "2" },
        new SelectListItem { Text = "CE", Value = "3" },
        new SelectListItem { Text = "EE", Value = "4" }
    };
            return View(new StudentCreateModel());
        }
        [HttpPost]
        [Route("Add", Name = "SubmitCreateStudent")]
        public IActionResult Create(StudentCreateModel model)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;

                // 1. Xử lý file upload
                if (model.AvatarFile != null)
                {
                    // 1a. Tìm đường dẫn đến thư mục wwwroot/images
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    // 1b. Tạo tên file duy nhất
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + model.AvatarFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    // 1c. Lưu file vào server
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        model.AvatarFile.CopyTo(fileStream);
                    }
                }

                // 2. Chuyển dữ liệu từ ViewModel (model) sang Model (newStudent)
                Student newStudent = new Student
                {
                    Id = listStudents.Any() ? listStudents.Max(s => s.Id) + 1 : 101,
                    Name = model.Name,
                    Email = model.Email,
                    Password = model.Password,
                    Branch = model.Branch,
                    Gender = model.Gender,
                    IsRegular = model.IsRegular,
                    DateOfBorth = model.DateOfBorth,
                    Address = model.Address,
                    AvatarUrl = uniqueFileName
                };

                // 4. Thêm sinh viên mới vào danh sách
                listStudents.Add(newStudent);

                // 5. Chuyển hướng về trang Index
                return RedirectToAction("Index");
            }

            // Nếu model không hợp lệ (ví dụ: thiếu Tên)
            // Load lại ViewBag và trả về form để người dùng sửa
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>() { 
                new SelectListItem { Text = "IT", Value = "1" },
                 new SelectListItem { Text = "BE", Value = "2" },
                new SelectListItem { Text = "CE", Value = "3" },
                new SelectListItem { Text = "EE", Value = "4" } };
            return View(model);
        }
    }
}
