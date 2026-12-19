using GymManagmentSystem.ModelView;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var train = await _trainerService.GetAllTRainerAsync(ct);
            return View(train);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainDetails = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainDetails is null)
            {
                TempData["ErrorMessage"] = "Train not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainDetails);
        }

        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A trainer with this email or number exists or is not old Enugh");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Succsufully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id , UpdateTrainerViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _trainerService.GetUpdateTrainerDetailsAsync(id, model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "No Changes were saved");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Updated Succsufully!";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync (id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Terainer Not Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id , CancellationToken ct)
        {
            var result = await _trainerService.DeleteTrainerAsync (id, ct);
            if (result)
                TempData["SuccuessMessage"] = "Trainer Delted Success";
            else
                TempData["ErrorMessage"] = "Can not Member Deleted!";
            return RedirectToAction(nameof(Index));
        }
    }
}
