using Assignment3.Entities;

namespace Assignment3.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);

        Task<int> UpdatePlanAsync(CancellationToken ct = default);
    }
}
