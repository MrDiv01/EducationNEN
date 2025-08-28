using Microsoft.AspNetCore.Mvc;
using StudyAbroad.Data;
using StudyAbroad.ViewModels;

namespace StudyAbroad.Controllers
{
    public class ExamController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExamController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            HomeViewModel homeViewModel = new HomeViewModel()
            {
                country = _context.Country.ToList()
            };
            return View(homeViewModel);
        }
    }
}
