using GymManagmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.Controllers
{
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
    }
}
