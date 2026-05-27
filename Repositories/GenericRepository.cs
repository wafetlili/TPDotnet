using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TP1.Data;

namespace TP1.Repositories
{
    
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly ApplicationDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        // Récupérer tous les éléments
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        // Récupérer un élément par son ID
        public async Task<T?> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        // Récupérer avec une condition
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        // Ajouter un élément
        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        // Ajouter plusieurs éléments
        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        // Modifier un élément
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        // Supprimer un élément
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        // Supprimer plusieurs éléments
        public void RemoveRange(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
        }

        // Compter
        public async Task<int> CountAsync()
        {
            return await _dbSet.CountAsync();
        }

        // Vérifier l'existence
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AnyAsync(predicate);
        }

        public async Task<int> SaveChangesAsync()
{
    return await _context.SaveChangesAsync();
}
    }
}