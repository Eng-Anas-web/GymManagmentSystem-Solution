using GymManagmentSystem.ModelView;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct )
        {
            var memberShip = await _memberShipService.GetAllMemberShipAsync(ct);
            return View(memberShip);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PouplateDropDownAsync(ct);

            return View(new CreateMemberShipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today});
        }

        private async Task PouplateDropDownAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetMemerForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
               await PouplateDropDownAsync(ct);
                return View(model);
            }

            var result = await _memberShipService.CreateMemberShipAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "MemberShip Created Successfully..";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not created this memberShip");
                await PouplateDropDownAsync(ct);
                return View(model);
            }
          
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId , CancellationToken ct = default)
        {

            var result = await _memberShipService.CancelMemberShipAsync(memberId , ct);
            if (result)
            {
                TempData["SuccessMessage"] = "MemberShip Cancle..";
            }
            else
            {
                TempData["ErrorMessage"] = "Can not Cancel Member Ship";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
