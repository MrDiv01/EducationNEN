using AirlineReservation.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Dtos;
using StudyAbroad.Models;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CountryController : Controller
    {

        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;
        public CountryController(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Country> countries =await _context.Country.ToListAsync();
            if (countries == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            return View(countries);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CountryDto homedec)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View();
            //}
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

            Country country = new Country()
            {
                Name = homedec.Name,
                Description = homedec.Description,
                Image = homedec.Image,
            };
            await _context.Country.AddAsync(country);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Country");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            TempData["Id"] = id;
            Country homedec = await _context.Country.FindAsync(id);
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            CountryDto homeTitlDto = new CountryDto()
            {
                Description = homedec.Description,
                Name = homedec.Name,
            };

            return View(homeTitlDto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(CountryDto homedec)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Country exsTitl = await _context.Country.FirstOrDefaultAsync(x => x.Id == (int)TempData["id"]);
            if (exsTitl == null)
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
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Country");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Country country = await _context.Country.FindAsync(id);
            if (country == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            FileMeneger2.DeleteFile(_env.WebRootPath, "uploads/HomePage", country.Image);
            _context.Country.Remove(country);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Country");
        }
    }
}
