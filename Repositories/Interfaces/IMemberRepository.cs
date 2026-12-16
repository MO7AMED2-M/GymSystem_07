using GymSystem_01.Entities;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
        Task<string?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }
}
