using Microsoft.AspNetCore.Mvc;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CustomErrorAdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
