using ModelValidations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ModelValidations.Controllers
{
    public class StudenttController : Controller
    {
        // GET: Studentt
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Create(StudentModel student)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Student Details saved successfully";
                ViewBag.Display = "Welcome Students";
                return View();
            }
            return View(student);
        }
    }
}