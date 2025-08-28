using AirlineReservation.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Dtos;
using StudyAbroad.Models;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AboutAdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        public AboutAdminController(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            About universiies = await _context.Abouts.FirstOrDefaultAsync();
            if (universiies == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            return View(universiies);
        }
        [HttpGet]
        public async Task<IActionResult> Update()
        {

            About homedec = await _context.Abouts.FirstAsync();
            if(!ModelState.IsValid)
            {
                return View();
            }
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }

            AboutDto homeTitlDto = new AboutDto()
            {
                Description = homedec.Description,
                Name = homedec.Title,
            };

            return View(homeTitlDto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(UniversityDto homedec)
        {
            About exsTitl = await _context.Abouts.FirstAsync();
            //if (!ModelState.IsValid)
            //{
            //    return View();
            //}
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
            exsTitl.Title = homedec.Name;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "AboutAdmin");
        }
    }
}
