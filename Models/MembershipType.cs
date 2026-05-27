using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TP1.Models
{
    public class MembershipType
    {
        [Key]
        public int Id { get; set; }

        public decimal SignUpFee { get; set; }      // Prix d'adhésion

        public int DurationInMonth { get; set; }    // Durée en mois

        public double DiscountRate { get; set; }    // Taux de réduction

        public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    }
}