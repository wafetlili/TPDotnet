namespace TP1.Models
{
    public class Customer
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Foreign Key
        public int MembershipTypeId { get; set; }

        // Navigation Property
        public MembershipType MembershipType { get; set; } = null!;

        // MANY TO MANY
        public ICollection<Movie> Movies { get; set; }
            = new List<Movie>();
    }
}