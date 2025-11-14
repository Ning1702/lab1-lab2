using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using thuchanh1.Models;
using System.Collections.Generic;
using System.Linq;

namespace thuchanh1.Controllers
{
    public class StudentController : Controller
    {
        private static List<Student> listStudents = new List<Student>();

        public StudentController()
        {
            if (listStudents.Count == 0)
            {
                listStudents = new List<Student>()
                {
                    new Student()
                    {
                        Id = 101,
                        Name = "Hải Nam",
                        Email = "nam@gmail.com",
                        Password = "12345678!",
                        Branch = Branch.IT,
                        Gender = Gender.Male,
                        IsRegular = true,
                        Address = "A1-2018",
                        DateOfBirth = new DateTime(2000,1,1),
                        Score = 8.5
                    },
                    new Student()
                    {
                        Id = 102,
                        Name = "Minh Tú",
                        Email = "tu@gmail.com",
                        Password = "abc@12345",
                        Branch = Branch.BE,
                        Gender = Gender.Female,
                        IsRegular = true,
                        Address = "A1-2019",
                        DateOfBirth = new DateTime(2001,1,1),
                        Score = 7.0
                    },
                    new Student()
                    {
                        Id = 103,
                        Name = "Hoàng Phong",
                        Email = "phong@gmail.com",
                        Password = "aa@12345",
                        Branch = Branch.CE,
                        Gender = Gender.Male,
                        IsRegular = false,
                        Address = "A1-2020",
                        DateOfBirth = new DateTime(1999,1,1),
                        Score = 6.8
                    },
                    new Student()
                    {
                        Id = 104,
                        Name = "Xuân Mai",
                        Email = "mai@gmail.com",
                        Password = "bb@12345",
                        Branch = Branch.EE,
                        Gender = Gender.Female,
                        IsRegular = false,
                        Address = "A1-2021",
                        DateOfBirth = new DateTime(1998,1,1),
                        Score = 9.2
                    }
                };
            }
        }

        public IActionResult Index()
        {
            return View(listStudents);
        }

        public IActionResult Create()
        {
            ViewBag.AllGenders = new List<SelectListItem>()
            {
                new SelectListItem {Text="Male", Value="0"},
                new SelectListItem {Text="Female", Value="1"}
            };

            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem {Text="IT", Value="0"},
                new SelectListItem {Text="BE", Value="1"},
                new SelectListItem {Text="CE", Value="2"},
                new SelectListItem {Text="EE", Value="3"}
            };

            return View();
        }

        [HttpPost]
        public IActionResult Create(Student s)
        {
            if (ModelState.IsValid)
            {
                s.Id = listStudents.Last().Id + 1;
                listStudents.Add(s);
                return RedirectToAction("Index");
            }

            ViewBag.AllGenders = new List<SelectListItem>()
            {
                new SelectListItem {Text="Male", Value="0"},
                new SelectListItem {Text="Female", Value="1"}
            };

            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem {Text="IT", Value="0"},
                new SelectListItem {Text="BE", Value="1"},
                new SelectListItem {Text="CE", Value="2"},
                new SelectListItem {Text="EE", Value="3"}
            };

            return View();
        }
    }
}
