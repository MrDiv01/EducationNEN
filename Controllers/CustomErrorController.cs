using Microsoft.AspNetCore.Mvc;

namespace StudyAbroad.Controllers
{
	public class CustomErrorController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
