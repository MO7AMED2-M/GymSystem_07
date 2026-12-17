using AutoMapper;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.Member;

namespace GymSystem_01.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Membership> membershipRepo;
        private readonly IAttachmentService attachmentService;
        private readonly IPlanRepository planRepo;

        public MemberService(IMemberRepository memberRepo, IMapper mapper, IGenericRepository<Membership> membershipRepo, IAttachmentService attachmentService, IPlanRepository planRepo)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentService = attachmentService;
            this.planRepo = planRepo;
        }

        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email)) 
                return false;
            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone)) 
                return false;

            using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MemberPhotos");

            var member = mapper.Map<Member>(createMember);
            member.Photo = photo;

            var result = await memberRepo.AddAsync(member, ct) > 0;

            if(result == false)
            {
                attachmentService.Delete(member.Photo, "MemberPhotos");
            }
            return result;

        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return false;

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now);
            if (flag) return false;

            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if(result && member.Photo is not null)
            {
                attachmentService.Delete(member.Photo, "MemberPhotos");
            }
            return result;

            
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);


            return memberVM;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member is null) return null;

            var now = DateTime.Now;

            var current = await membershipRepo.GetFirstOrDefault(
                M => M.MemberId == id && M.StartDate <= now && M.EndDate > now, ct);

            current ??= await membershipRepo.GetFirstOrDefault(
                M => M.MemberId == id && M.StartDate > now, ct);

            var plan = current is null ? null : await planRepo.GetPlanByIdAsync(current.PlanId, ct);

            return new MemberDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirty = member.DateOfBirty.ToString("d MMM yyyy"),
                Address = $"{member.Address.BuildingNumber}-{member.Address.street}-{member.Address.Country}",
                PlanName = plan?.Name,
                MembershipStatus = current?.Status,
                MembershipStartDate = current?.StartDate.ToString("d MMM yyyy"),
                MembershipEndDate = current?.EndDate.ToString("d MMM yyyy")
            };
        }

        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(memberId, ct);
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(m => m.Id == id, ct);
            if (member is null) return null;
            var MemVM = mapper.Map<UpdateMemberViewModel>(member);
            return MemVM;
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct: ct);
            if (member is null) return false;
            if (await memberRepo.AnyAsync(M => M.Email == updateMember.Email && M.Id != id)) return false;
            if (await memberRepo.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id)) return false;

            mapper.Map(updateMember, member);

            return await memberRepo.UpdateAsync(ct) > 0;

        }
    }
}
