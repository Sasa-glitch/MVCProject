using Assignment3.Contexts;
using Assignment3.Entities;
using Assignment3.Repositories.Classes;
using Assignment3.Repositories.Interfaces;
using Assignment3.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment3.Controllers
{
    public class PlanController: Controller
    {

        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var plansView = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Name = p.Name,
                Price = p.Price,
            });
            return View(plansView);
        }
        #endregion

        #region Edit get and post
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan == null || !plan.IsActive) 
            {
                TempData["ErrorMessage"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            bool hasMembers = await _membershipRepository.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (hasMembers) 
            {
                TempData["ErrorMessage"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            var planViewModel = new UpdatePlanViewModel() { Description = plan.Description, DurationDays = plan.DurationDays, PlanName = plan.Name, Price = plan.Price };

            return View(planViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute]int id, UpdatePlanViewModel updatedPlan,CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedPlan);

            var plan = await _planRepository.GetPlanByIdAsync(id);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            bool hasMembers = await _membershipRepository.AnyAsync(x => x.PlanId == id && x.EndDate > DateTime.Now, ct);
            if (hasMembers)
            {
                TempData["ErrorMessage"] = "This plan can't be edited";
                return RedirectToAction(nameof(Index));
            }
            plan.Description = updatedPlan.Description;
            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdatePlanAsync(ct) > 0;
            if (result )
            {
                TempData["SuccessMessage"] = "Plan was updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
        }
        #endregion
    }
}
