using Assignment2.Entities;

namespace Assignment2.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetPlanById(int id, CancellationToken ct = default);
    }
}
