using AirlineReservation.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Dtos;
using StudyAbroad.Models;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class UniversityController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public UniversityController(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var universiies = await _context.Universities.Include(x => x.Country).ToListAsync();

            if (universiies == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            return View(universiies);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Countries = await _context.Country.ToListAsync();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(UniversityDto homedec)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            if (homedec.ImageFile.ContentType != "image/png" && homedec.ImageFile.ContentType != "image/jpeg")
            {
                ModelState.AddModelError("ImageFile", "Ancaq PNG ve JPG ola biler");
                return View();
            }
            if (homedec.ImageFile.Length > 3145728)
            {
                ModelState.AddModelError("ImageFile", "Sekilin Olcusu 3mb dan boyuk ola bilmez");
                return View();
            }
            string name = homedec.ImageFile.FileName;

            homedec.Image = FileMeneger2.SaveFile(_env.WebRootPath, "uploads/HomePage", homedec.ImageFile);

            University country = new University()
            {
                Name = homedec.Name,
                Description = homedec.Description,
                Image = homedec.Image,
                CountryId = homedec.CountryId,
            };
            await _context.Universities.AddAsync(country);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "University");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            TempData["Id"] = id;
            ViewBag.Countries = await _context.Country.ToListAsync();

            University homedec = await _context.Universities.FindAsync(id);
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (homedec == null || id == 0)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            UniversityDto homeTitlDto = new UniversityDto()
            {
                Description = homedec.Description,
                Name = homedec.Name,
                CountryId = homedec.CountryId,
            };

            return View(homeTitlDto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UniversityDto homedec)
        {
            University exsTitl = await _context.Universities.FirstOrDefaultAsync(x => x.Id == (int)TempData["id"]);
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (exsTitl == null || homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            if (homedec.ImageFile.ContentType != "image/png" && homedec.ImageFile.ContentType != "image/jpeg")
            {
                ModelState.AddModelError("ImageFile", "Ancaq PNG ve JPG ola biler");
                return View();
            }
            if (homedec.ImageFile.Length > 3145728)
            {
                ModelState.AddModelError("ImageFile", "Sekilin Olcusu 3mb dan boyuk ola bilmez");
                return View();
            }
            string name = homedec.ImageFile.FileName;
            FileMeneger2.DeleteFile(_env.WebRootPath, "uploads/HomePage", exsTitl.Image);
            exsTitl.Image = FileMeneger2.SaveFile(_env.WebRootPath, "uploads/HomePage", homedec.ImageFile);
            exsTitl.Description = homedec.Description;
            exsTitl.Name = homedec.Name;
            exsTitl.CountryId = homedec.CountryId;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "University");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            University country = await _context.Universities.FindAsync(id);
    
            if (country == null || id==0)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            if (country == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            FileMeneger2.DeleteFile(_env.WebRootPath, "uploads/HomePage", country.Image);
            _context.Universities.Remove(country);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "University");
        }
    }
}
