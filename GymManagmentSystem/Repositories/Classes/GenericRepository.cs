using GymManagmentSystem.Context;
using GymManagmentSystem.Entities;
using GymManagmentSystem.Repositories.InterFaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentSystem.Repositories.Classes
{
    public class GenericRepository<IEnitity> : IGenericRepository<IEnitity> where IEnitity : BaseEntity
    {
        protected readonly GymDbContext _dbContext;
        protected readonly DbSet<IEnitity> _set;

        public GenericRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _set = dbContext.Set<IEnitity>();
        }

        public async Task<int> AddSync(IEnitity entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await SaveAsync(ct);
        }

        public Task<bool> AnyAsync(Expression<Func<IEnitity, bool>> predicat, CancellationToken ct = default)
        {
            return _set.AnyAsync(predicat, ct);
        }

        public async Task<int> CountAsync(Expression<Func<IEnitity, bool>>? predicate = null, CancellationToken ct = default)
        => predicate is null ? await _set.CountAsync(ct) : await _set.CountAsync(predicate, ct);

        public async Task<int> DeleteAsync(IEnitity entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<IEnitity?> FirsOrDefaultAsync(Expression<Func<IEnitity, bool>> predicate, bool tracing = false, CancellationToken ct = default)
        {
            IQueryable<IEnitity> query = tracing? _set : _set.AsNoTracking();
            return await query.FirstOrDefaultAsync(predicate, ct);
        }

        public async Task<IEnumerable<IEnitity>> GetAllAsync(CancellationToken ct = default)
        {
            IQueryable<IEnitity> query = _set.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
