using ToDo.Core.Entities;

namespace ToDo.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    ITaskRepository Tasks { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<User> Users { get; }

    Task<int> SaveChangesAsync();
}