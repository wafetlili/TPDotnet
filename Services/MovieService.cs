using TP1.Models;
using TP1.Repositories;

namespace TP1.Services
{
    
    public class MovieService : IMovieService
    {
        private readonly IGenericRepository<Movie> _movieRepository;

        public MovieService(IGenericRepository<Movie> movieRepository)
        {
            _movieRepository = movieRepository;
        }

        // Récupérer tous les films
        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        // Récupérer un film par son ID
        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _movieRepository.GetByIdAsync(id);
        }

        // Ajouter un film
        public async Task AddMovieAsync(Movie movie)
        {
            await _movieRepository.AddAsync(movie);
            await _movieRepository.SaveChangesAsync(); // À ajouter dans le repository
        }

        // Modifier un film
        public async Task UpdateMovieAsync(Movie movie)
        {
            _movieRepository.Update(movie);
            await _movieRepository.SaveChangesAsync();
        }

        // Supprimer un film
        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            if (movie != null)
            {
                _movieRepository.Remove(movie);
                await _movieRepository.SaveChangesAsync();
            }
        }

        // ========== MÉTHODES LINQ ==========

        // TP4 question 2: Films par genre (LINQ)
        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId)
        {
            var movies = await _movieRepository.GetAllAsync();
            return movies.Where(m => m.GenreId == genreId);
        }

        // TP4 question 2: Films triés par nom (ordre croissant)
        public async Task<IEnumerable<Movie>> GetMoviesOrderedByNameAsync()
        {
            var movies = await _movieRepository.GetAllAsync();
            return movies.OrderBy(m => m.Name);
        }

        // Récupérer les films avec leurs genres (pour affichage)
        public async Task<IEnumerable<Movie>> GetMoviesWithGenreAsync()
        {
            // Note: Pour inclure le Genre, il faudrait un repository spécifique
            return await _movieRepository.GetAllAsync();
        }
    }
}