using GymManagmentSystem.ModelView;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace GymManagmentSystem.Controllers
{
    [Authorize]
    public class MemberShipsController : Controller
    {
        private readonly IMemberShipsService _memberShipsService;

        public MemberShipsController(IMemberShipsService memberShipsService)
        {
            _memberShipsService = memberShipsService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var member = await _memberShipsService.GetAllMemberAsync(ct);
            return View(member);
        }

        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var memberDetails = await _memberShipsService.GetMemberDetailsAsync(id, ct);
            if(memberDetails is null)
            {
                TempData["ErrorMessage"] = "Member not Details";
                return RedirectToAction(nameof(Index));
            }
            return View(memberDetails);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model ,  CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(model);
            var result = await _memberShipsService.CreateMemberAsync(model, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A member with this email or number exists or is not old Enugh");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member Created Succsufully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var member = await _memberShipsService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel model , CancellationToken ct ){
            if (!ModelState.IsValid) return View(model);
            var result = await _memberShipsService.UpdateMemberDetailsAsync(id, model, ct);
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
            var member = await _memberShipsService.GetMemberDetailsAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not  Found!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirm(int id ,  CancellationToken ct)
        {
            var result = await _memberShipsService.DeleteMemberAsync(id, ct);
            if (result)
            
                TempData["SuccessMessage"] = "Member Deleted Successfully!";
            
            else
            
                TempData["ErrorMessage"] = "Can not Member Deletes.";
            
            return RedirectToAction(nameof(Index));
        }

    }
}
