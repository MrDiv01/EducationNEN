
using Microsoft.AspNetCore.Mvc;

namespace AirlineReservation.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {

        public IActionResult Index()
        {
            return View();
        }
        //public async Task<IActionResult> CreateAdmin()
        //{
        //    AppUser appUser = new AppUser()
        //    {
        //        FullName = "Nurlan Mammadov",
        //        UserName = "Admin",
                
        //    };
        //    var result =  await _userManager.CreateAsync(appUser,"Admin123");
        //    return Ok(result);
        //}
    }
}
