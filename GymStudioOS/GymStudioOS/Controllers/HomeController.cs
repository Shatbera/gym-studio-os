using System.Diagnostics;
using GymStudioOS.Constants;
using GymStudioOS.Models;
using GymStudioOS.Models.Gym.Data;
using GymStudioOS.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using GymStudioOS.Data;
using GymStudioOS.Models.Gym.View;

namespace GymStudioOS.Controllers
{
    public class HomeController : Controller
    {
        private readonly IRepository<Gym> _gymRepository;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IRepository<GymUserRole> _gymUserRoleRepository;

        public HomeController(IRepository<Gym> gymRepository, UserManager<ApplicationUser> userManager, IRepository<GymUserRole> gymUserRoleRepository)
        {
            _gymRepository = gymRepository;
            _userManager = userManager;
            _gymUserRoleRepository = gymUserRoleRepository;
        }

        public IActionResult Index()
        {
            return RedirectToAction("MyGyms");
        }

        [Authorize]
        public async Task<IActionResult> MyGyms()
        {
            var userId = _userManager.GetUserId(User);
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var myRoles = await _gymUserRoleRepository.WhereAsync(r => r.UserId == userId);
            var gyms = await _gymRepository.GetAllAsync();
            var myGyms = gyms
                .Where(g => g.OwnerId == userId || myRoles.Any(r => r.GymId == g.Id))
                .GroupBy(g => g.Id)
                .Select(g => g.First())
                .ToList();
            var gymViews = myGyms.Select(g => new GymSummaryVm
            {
                GymId = g.Id,
                Name = g.Name,
                Description = "Premium fitness center in the heart of downtown with state-of-the-art equipment",
                Phone = g.Phone,
                Address = "123 Main St, Downtown",
            }).ToList();
            MyGymsVm myGymsVm = new MyGymsVm
            {
                Gyms = gymViews
            };
            return View(myGymsVm);
        }

        public IActionResult Privacy()
        {
            ViewBag.AppName = AppConstants.APP_NAME;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
