using Microsoft.AspNetCore.Http;

namespace TP1.Models
{
    public class MovieVM
    {
        public Movie Movie { get; set; } = new Movie();
        public IFormFile? Photo { get; set; }
    }
}