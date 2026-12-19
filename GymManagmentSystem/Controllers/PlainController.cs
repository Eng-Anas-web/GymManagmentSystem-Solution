using GymManagmentSystem.ModelView;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class PlainController : Controller
    {
        private readonly IPlainService _plainService;

        public PlainController(IPlainService plainService)
        {
           _plainService = plainService;
        }
        public async Task<IActionResult> Index()
        {
            var PlainsModel = await _plainService.GetAllPlainAsync();
            
            return View(PlainsModel);
        }

        [HttpGet]
        [Authorize(Roles ="admin")]
        public async Task<ActionResult> Edit(int id , CancellationToken ct )
        {
            var plan = await _plainService.GetPlainViewModelAsync(id);  
            if(plan is null)
            {
                TempData["ErrorMessage"] = "This Plain Cant Edit";
                return RedirectToAction(nameof(Index));
            }
            

                return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([FromRoute] int id , UpdateModel updateModel , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updateModel);


            var result = await _plainService.UpdatePlainAsync(id , updateModel , ct);
            if(!result)
            {
                TempData["ErrorMessage"] = "This Plain has MemberShup";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Plan Update Successfully!.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ToggleStatus(int id , CancellationToken ct)
        {
            var result = await _plainService.ToggleActivationAsync(id , ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Status Change";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild to Change Plan Status";
            }

            return RedirectToAction(nameof(Index));
            
        }
    }
}
