using TP1.Models;
using System.Collections.Generic;

namespace TP1.ViewModels
{
    public class CustomerMoviesViewModel
    {
        public Customer Customer { get; set; } = new Customer();
        public List<Movie> Movies { get; set; } = new List<Movie>();
    }
}
