using Assignment2.Contexts;
using Assignment2.Repositories.Classes;
using Assignment2.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment2.Controllers
{
    public class PlanController: Controller
    {

        private readonly IPlanRepository _planRepository;
        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans =  await _planRepository.GetAllAsync(ct);
            return View(plans);
        }
    }
}
