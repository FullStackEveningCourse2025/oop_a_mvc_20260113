using Microsoft.AspNetCore.Mvc;

namespace oop_a_mvc_20260113.Controllers
{
    public class SubjectsController : Controller
    {
    
        private static List<string> GetSubjects() => new List<string>
    {
        "Mathematics",
        "Physics",
        "Chemistry",
        "Biology",
        "History",
        "Geography",
        "English Literature",
        "Computer Science",
        "History of Batman"
    };

        public IActionResult Index()
        {

            var subjects = GetSubjects();



            return View(subjects);
        }
    }
}
