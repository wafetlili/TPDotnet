// Interface pour les services spécifiques aux films

using TP1.Models;

namespace TP1.Services
{
   
    public interface IMovieService
    {
        // Méthodes CRUD de base
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task AddMovieAsync(Movie movie);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);
        
        // Méthodes spécifiques (LINQ)
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId);
        Task<IEnumerable<Movie>> GetMoviesOrderedByNameAsync();
        Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
    }
}