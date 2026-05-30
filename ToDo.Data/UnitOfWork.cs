using ToDo.Core.Entities;
using ToDo.Core.Interfaces;
using ToDo.Data.Repositories;

namespace ToDo.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private bool _disposed = false; // Флаг, чтобы не удалять контекст дважды

    public ITaskRepository Tasks { get; private set; }
    public IGenericRepository<Category> Categories { get; private set; }
    public IGenericRepository<User> Users { get; private set; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        // Инициализация репозиториев
        Tasks = new TaskRepository(_context);
        Categories = new GenericRepository<Category>(_context);
        Users = new GenericRepository<User>(_context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    // --- Реализация Dispose Pattern ---
    public void Dispose()
    {
        Dispose(true);
        // Говорим сборщику мусора, что объект уже очищен
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // Очищаем управляемые ресурсы (наш DbContext)
                _context.Dispose();
            }
            _disposed = true;
        }
    }
    // ----------------------------------
}