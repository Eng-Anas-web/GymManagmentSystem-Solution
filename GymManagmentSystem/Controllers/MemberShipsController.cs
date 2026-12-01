using AutoMapper.Execution;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
    public class MemberShipsController : Controller
    {
        private readonly IMemberShipsService _memberShipsService;

        public MemberShipsController(IMemberShipsService memberShipsService)
        {
            _memberShipsService = memberShipsService;
        }
        public async Task<IActionResult> Index(CancellationToken ct) {

            var members = await _memberShipsService.GetAllAsync(ct);
            return View(members);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct) {

            var member = await _memberShipsService.GetMemberDatilsAsync(id , ct);

           if (member is null)

             TempData["ErrorMessage"] = "Member not found";
            RedirectToAction(nameof(Index));

            return View(member);
        }
    }
}
