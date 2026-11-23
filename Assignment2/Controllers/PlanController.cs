using Assignment2.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Controllers
{
    public class PlanController: Controller
    {
        private GymDbContext _Context = new GymDbContext();
        public async Task<IActionResult> Index()
        {
            var plans =  await _Context.Plans.ToListAsync();
            return View(plans);
        }
    }
}
