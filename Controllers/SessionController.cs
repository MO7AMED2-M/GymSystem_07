using GymManagement.ViewModels.SessionViewModels;
using GymSystem_01.Services.Classes;
using GymSystem_01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystem_01.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            return View(session);
        }

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await PopulateTrainersDropdownAsync(ct);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel vm, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(ct);
                return View(vm);
            }

            var (success, error) = await sessionService.CreateSessionAsync(vm, ct);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateTrainersDropdownAsync(ct);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Session scheduled successfully!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateTrainersDropdownAsync(CancellationToken ct = default)
        {
            var trainers = await sessionService.GetTrainerSelectListAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var vm = await sessionService.GetSessionForUpdateAsync(id, ct);
            if (vm is null) return NotFound();

            await PopulateTrainersDropdownAsync(ct);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel vm, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainersDropdownAsync(ct);
                return View(vm);
            }

            var (success, error) = await sessionService.UpdateSessionAsync(id, vm, ct);

            if (!success && error is null)
                return NotFound();

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                await PopulateTrainersDropdownAsync(ct);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Session updated successfully!";
            return RedirectToAction(nameof(Details), new { id });
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null) return NotFound();

            return View(session);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            var (success, _) = await sessionService.DeleteSessionAsync(id, ct);

            if (!success)
            {
                TempData["ErrorMessage"] = "Only sessions that haven't started yet can be deleted.";
                return RedirectToAction(nameof(Details), new { id });
            }

            TempData["SuccessMessage"] = "Session deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}