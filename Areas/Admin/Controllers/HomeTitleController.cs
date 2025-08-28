using AirlineReservation.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Dtos;
using StudyAbroad.Models;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]

    public class HomeTitleController : Controller
    {
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;
        public HomeTitleController(IWebHostEnvironment env, ApplicationDbContext context)
        {
            _env = env;
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            List<Slider> slider = await _context.Slider.ToListAsync();
            if (slider == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            return View(slider);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(HomeTitlDto homedec)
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

            Slider slider = new Slider()
            {
                ButtonText = homedec.ButtonText,
                ButtonUrl = homedec.ButtonUrl,
                Description = homedec.Description,
                Title = homedec.Title,
                Image = homedec.Image,
            };
            await _context.Slider.AddAsync(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "HomeTitle");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {
            TempData["Id"] = id;
            Slider homedec = await _context.Slider.FindAsync(id);
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            if (homedec == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            HomeTitlDto homeTitlDto = new HomeTitlDto()
            {
                ButtonText = homedec.ButtonText,
                ButtonUrl = homedec.ButtonUrl,
                Description = homedec.Description,
                Title = homedec.Title,
            };

            return View(homeTitlDto);
        }
        [HttpPut]
        public async Task<IActionResult> Update(HomeTitlDto homedec)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            Slider exsTitl = await _context.Slider.FirstOrDefaultAsync(x => x.Id == (int)TempData["id"]);
            if(exsTitl == null)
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
            exsTitl.Title = homedec.Title;
            exsTitl.Description = homedec.Description;
            exsTitl.ButtonText = homedec.ButtonText;
            exsTitl.ButtonUrl = homedec.ButtonUrl;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "HomeTitle");

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            Slider slider = await _context.Slider.FindAsync(id);
            if (slider == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            FileMeneger2.DeleteFile(_env.WebRootPath, "uploads/HomePage", slider.Image);
            _context.Slider.Remove(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "HomeTitle");

        }
    }
}
