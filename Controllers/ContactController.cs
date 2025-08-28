using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudyAbroad.Data;
using StudyAbroad.Notifications.Slack;
using StudyAbroad.ViewModels;

namespace StudyAbroad.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly SlackService _slackService;
        public ContactController(ApplicationDbContext context, SlackService slackService)
        {
            _context = context;
            _slackService = slackService;

        }
        public async Task<IActionResult> Index()
        {
            ContatViewModel contatViewModel = new ContatViewModel()
            {
                contact = await _context.Contacts.FirstAsync()
            };
            return View(contatViewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Communication(ContatViewModel viewModel)
        {
            if (viewModel.communication == null)
            {
                return RedirectToAction("Index", "Customerror");
            }
            await _context.Communications.AddAsync(viewModel.communication);
            await _context.SaveChangesAsync();
            _slackService.SendRegisterUserInfo(viewModel.communication.Name + " , " + viewModel.communication.SurName + " , " + viewModel.communication.Phone + " , " + viewModel.communication.Message + " , " + DateTime.Now);

            return RedirectToAction("Index", "Home");
        }
    }
}
