using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.Data;
using System.Linq;

namespace TP1.Controllers
{
    public class MembershipTypeController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MembershipTypeController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Liste des abonnements
        public IActionResult Index()
        {
            var membershipTypes = _db.MembershipTypes.ToList();
            return View(membershipTypes);
        }

        // Formulaire d'ajout (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Ajouter un abonnement (POST)
        [HttpPost]
        public IActionResult Create(decimal SignUpFee, int DurationInMonth, double DiscountRate)
        {
            MembershipType membership = new MembershipType
            {
                SignUpFee = SignUpFee,
                DurationInMonth = DurationInMonth,
                DiscountRate = DiscountRate
            };
            
            _db.MembershipTypes.Add(membership);
            _db.SaveChanges();
            
            return RedirectToAction("Index");
        }

        // Formulaire de modification (GET)
        public IActionResult Edit(int id)
        {
            var membership = _db.MembershipTypes.FirstOrDefault(m => m.Id == id);
            if (membership == null) return NotFound();
            return View(membership);
        }

        // Modifier un abonnement (POST)
        [HttpPost]
        public IActionResult Edit(int id, decimal SignUpFee, int DurationInMonth, double DiscountRate)
        {
            var membership = _db.MembershipTypes.FirstOrDefault(m => m.Id == id);
            if (membership != null)
            {
                membership.SignUpFee = SignUpFee;
                membership.DurationInMonth = DurationInMonth;
                membership.DiscountRate = DiscountRate;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Formulaire de suppression (GET)
        public IActionResult Delete(int id)
        {
            var membership = _db.MembershipTypes.FirstOrDefault(m => m.Id == id);
            if (membership == null) return NotFound();
            return View(membership);
        }

        // Supprimer un abonnement (POST)
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var membership = _db.MembershipTypes.FirstOrDefault(m => m.Id == id);
            if (membership != null)
            {
                _db.MembershipTypes.Remove(membership);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}