using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ApplealsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplealsController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
             var messages =await _context.Communications.Where(x=>x.Called == false).ToListAsync();
            return View(messages);
        }
        [HttpGet]
        public async Task<IActionResult> Call(int id)
        {
            var message =await _context.Communications.FirstOrDefaultAsync(x => x.Id == id);
            message.Called = true;
            message.UpdateTime = DateTime.Now;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index","Appleals");
        }
        [HttpGet]
        public async Task<IActionResult> callhis()
        {
            var result =await _context.Communications.Where(x=>x.Called == true).ToListAsync();
            return View(result);
        }
    }
}
