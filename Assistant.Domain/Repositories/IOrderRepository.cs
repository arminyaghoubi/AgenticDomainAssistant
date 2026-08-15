using Assistant.Domain.Entities;

namespace Assistant.Domain.Repositories;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id);
}
