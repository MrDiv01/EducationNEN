using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.ViewModels;

namespace StudyAbroad.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            HomeViewModel homeViewModel = new HomeViewModel()
            {
                slider = await _context.Slider.ToListAsync(),
                 country = await _context.Country.ToListAsync(),
            };
            return View(homeViewModel);
        }
    }
}
