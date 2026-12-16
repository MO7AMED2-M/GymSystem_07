using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Runtime.InteropServices;

namespace GymSystem_01.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member>, IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public MemberRepository(GymDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return dbContext.Members.AsNoTracking().Where(M => M.Id == memberId).Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }
}
