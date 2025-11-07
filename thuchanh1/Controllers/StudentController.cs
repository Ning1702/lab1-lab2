using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using thuchanh1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;

namespace thuchanh1.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> listStudents = new();
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public StudentController(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;

            if (!listStudents.Any())
            {
                var defaultAvatar = "/images/students/anh-avatar-mac-dinh.webp";
                listStudents = new List<Student>
                {
                    new Student{ Id=101, Name="Hải Nam", Branch=Branch.IT, Gender=Gender.Male, IsRegular=true,  Address="A1-2018", Email="nam@g.com",  DateOfBirth=DateTime.MinValue, AvatarPath=defaultAvatar },
                    new Student{ Id=102, Name="Minh Tú", Branch=Branch.BE, Gender=Gender.Female, IsRegular=true, Address="A1-2019", Email="tu@g.com",   DateOfBirth=DateTime.MinValue, AvatarPath=defaultAvatar },
                    new Student{ Id=103, Name="Hoàng Phong", Branch=Branch.CE, Gender=Gender.Male, IsRegular=false, Address="A1-2020", Email="phong@g.com", DateOfBirth=DateTime.MinValue, AvatarPath=defaultAvatar },
                    new Student{ Id=104, Name="Xuân Mai", Branch=Branch.EE, Gender=Gender.Female, IsRegular=false, Address="A1-2021", Email="mai@g.com",   DateOfBirth=DateTime.MinValue, AvatarPath=defaultAvatar }
                };
            }
        }

        public IActionResult Index() => View(listStudents);

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>
            {
                new SelectListItem{ Text="IT", Value="1"},
                new SelectListItem{ Text="BE", Value="2"},
                new SelectListItem{ Text="CE", Value="3"},
                new SelectListItem{ Text="EE", Value="4"},
            };
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Student s, IFormFile? avatar)
        {
            if (avatar is not null && avatar.Length > 0)
            {
                var permitted = _config.GetSection("FileUpload:PermittedExtensions").Get<string[]>() ?? Array.Empty<string>();
                var sizeLimit = _config.GetValue<long>("FileUpload:SizeLimitBytes", 2 * 1024 * 1024);
                var ext = Path.GetExtension(avatar.FileName).ToLowerInvariant();

                if (!permitted.Contains(ext))
                    ModelState.AddModelError("Avatar", $"Chỉ cho phép: {string.Join(", ", permitted)}");

                if (avatar.Length > sizeLimit)
                    ModelState.AddModelError("Avatar", $"Kích thước tối đa {sizeLimit / (1024 * 1024)}MB");

                if (!ModelState.IsValid)
                    return View(s);

                var fileName = $"{Guid.NewGuid():N}{ext}";
                var targetFolder = _config.GetValue<string>("FileUpload:TargetFolder") ?? "images/students";
                var saveRoot = Path.Combine(_env.WebRootPath, targetFolder);
                Directory.CreateDirectory(saveRoot);

                var fullPath = Path.Combine(saveRoot, fileName);
                using (var stream = System.IO.File.Create(fullPath))
                {
                    await avatar.CopyToAsync(stream);
                }

                s.AvatarPath = $"/{targetFolder}/{fileName}";
            }

            if (string.IsNullOrEmpty(s.AvatarPath))
                s.AvatarPath = "/images/students/anh-avatar-mac-dinh.webp";

            s.Id = (listStudents.Any() ? listStudents.Last().Id : 100) + 1;
            listStudents.Add(s);
            return View("Index", listStudents);
        }
    }
}
