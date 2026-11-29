using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.Classes;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Controllers
{
    public class PlainController : Controller
    {
        private IPlanRepository _planRepository;
        private readonly IMemberShips _memberShips;

        public PlainController(IPlanRepository planRepository , IMemberShips memberShips)
        {
            _planRepository = planRepository;
            _memberShips = memberShips;
        }
        public async Task<IActionResult> Index()
        {
            var Plans = await _planRepository.GetAllAsync();
            return View(Plans);
        }

        [HttpGet]
        public async Task<ActionResult> Edit(int id , CancellationToken ct )
        {
            var plan = await _planRepository.GetPlainById( id );  
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plain Cant Edit";
                return RedirectToAction(nameof(Index));
            }
            var hasMemberShipAsync = await _memberShips.AnyAsync(m => m.PlainId == id && m.EndDate > DateTime.Now, ct);
                if (hasMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plain has MemberShup";
                return RedirectToAction(nameof(Index));
            }

                return View(plan);
        }

        [HttpPost]
        public async Task<ActionResult> Edit([FromRoute] int id , Plain updateModel , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateModel);
            var plan = await _planRepository.GetPlainById(id);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This Plain Cant Edit";
                return RedirectToAction(nameof(Index));
            }
            var hasMemberShipAsync = await _memberShips.AnyAsync(m => m.PlainId == id && m.EndDate > DateTime.Now, ct);
            if (hasMemberShipAsync)
            {
                TempData["ErrorMessage"] = "This Plain has MemberShup";
                return RedirectToAction(nameof(Index));
            }

            plan.Price = updateModel.Price;
            plan.DurationDays = updateModel.DurationDays;
            plan.Description = updateModel.Description;

            var result = await _planRepository.UpdateAsync(ct);
            if(result == 0)
            {
                TempData["ErrorMessage"] = "This Plain has MemberShup";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Update Successfully!.";

            return RedirectToAction(nameof(Index));
        }
    }
}
