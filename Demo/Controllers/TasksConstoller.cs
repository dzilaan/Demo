using Microsoft.AspNetCore.Mvc;

namespace Demo.Controllers
{
    public class TasksConstoller : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
