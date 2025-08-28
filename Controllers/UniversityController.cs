using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Models;

namespace StudyAbroad.Controllers
{
    public class UniversityController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UniversityController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(int id)
        {
            List<University> university =await _context.Universities.Where(x=>x.CountryId == id).ToListAsync();
            return View(university);
        }
        public async Task<IActionResult> Detail(int id)
        {
            University university =await _context.Universities.FirstOrDefaultAsync(x => x.Id == id);
            return View(university);
        }
    }
}
