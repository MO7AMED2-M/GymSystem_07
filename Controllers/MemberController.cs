using GymSystem_01.Services.Classes;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.Member;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;

namespace GymSystem_01.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        public MemberController(IMemberService memberService,
                                IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await memberService.GetMemberDetailsAsync(id, ct);
            if (member is null) return NotFound();

            return View(member);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newMember);
            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild to add new Member");
                return View(newMember);
            }
            TempData["SuccessMessage"] = "Member added successfully!";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMassage"] = "Member not found!";
                return RedirectToAction(nameof(Index));
            }
            return View(member);

        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id ,UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);
            var result = await memberService.UpdateMemberAsync(id, updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To Update Member");
                return View(updateMember);
            }
            TempData["SuccessMessage"] = "Member Update Successfully";
            return RedirectToAction(nameof(Index));

        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if(memberVM is null)
            {
                TempData["ErrorMessage"] = "Member Not Found!";
                return RedirectToAction(nameof(Index));
            }

            return View(memberVM);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete this Member";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();

            var file = attachmentService.GetFile(photo, "MemberPhotos");

            if (file is null) return NotFound();

            return File(file.Value.stream, file.Value.ContentType);
        }

    }
}
