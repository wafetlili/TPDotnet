namespace TP1.Models
{
    public class Movie
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        // Foreign Key
        public int? GenreId { get; set; }

        // Navigation Property
        public Genre? Genre { get; set; }

        public string? ImageFile { get; set; }

        public DateTime? MovieDateTime { get; set; }

        // MANY TO MANY
        public ICollection<Customer> Customers { get; set; }
            = new List<Customer>();
    }
}