using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Dtos;
using StudyAbroad.Models;

namespace StudyAbroad.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ContactAdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactAdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            Contact contact = await _context.Contacts.FirstAsync();

            if (contact == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            return View(contact);
        }
        [HttpGet]
        public async Task<IActionResult> Update()
        {
            Contact contact = await _context.Contacts.FirstAsync();
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (contact == null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            ContactDto contactDto = new ContactDto()
            {
                Location = contact.Location,
                Mail = contact.Mail,
                Phone = contact.Phone,
            };
            return View(contactDto);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ContactDto contact)
        {
            Contact contacts = await _context.Contacts.FirstAsync();
            if (!ModelState.IsValid)
            {
                return View();
            }
            if (contacts == null || contact ==null)
            {
                return RedirectToAction("Index", "CustomErrorAdmin");
            }
            contacts.Location = contact.Location;
             contacts.Mail = contact.Mail;
             contacts.Phone = contact.Phone;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index","ContactAdmin");
        }
    }
}
