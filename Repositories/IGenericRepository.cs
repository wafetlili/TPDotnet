using System.Linq.Expressions;

namespace TP1.Repositories
{
   
    public interface IGenericRepository<T> where T : class
    {
        // Récupérer tous les éléments
        Task<IEnumerable<T>> GetAllAsync();
        
        // Récupérer un élément par son ID
        Task<T?> GetByIdAsync(int id);
        
        // Récupérer des éléments avec une condition (ex: Where)
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        
        // Ajouter un élément
        Task AddAsync(T entity);
        
        // Ajouter plusieurs éléments
        Task AddRangeAsync(IEnumerable<T> entities);
        
        // Modifier un élément
        void Update(T entity);
        
        // Supprimer un élément
        void Remove(T entity);
        
        // Supprimer plusieurs éléments
        void RemoveRange(IEnumerable<T> entities);
        
        // Compter le nombre d'éléments
        Task<int> CountAsync();

        
         Task<int> SaveChangesAsync();
        
        // Vérifier si un élément existe
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    }
}