using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace TP1.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CustomerController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Liste des clients
        public IActionResult Index()
        {
            var customers = _db.Customers.Include(c => c.MembershipType).ToList();
            return View(customers);
        }

        // Formulaire d'ajout (GET)
        public IActionResult Create()
        {
            ViewBag.MembershipTypes = _db.MembershipTypes.ToList();
            return View();
        }

        // Ajouter un client (POST)
        [HttpPost]
        public IActionResult Create(string Name, string Email, int MembershipTypeId)
        {
            if (!string.IsNullOrEmpty(Name))
            {
                Customer customer = new Customer
                {
                    Name = Name,
                    Email = Email,
                    MembershipTypeId = MembershipTypeId
                };
                _db.Customers.Add(customer);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Formulaire de modification (GET)
        public IActionResult Edit(int id)
        {
            var customer = _db.Customers.FirstOrDefault(c => c.Id == id);
            if (customer == null) return NotFound();
            ViewBag.MembershipTypes = _db.MembershipTypes.ToList();
            return View(customer);
        }

        // Modifier un client (POST)
        [HttpPost]
        public IActionResult Edit(int id, string Name, string Email, int MembershipTypeId)
        {
            var customer = _db.Customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                customer.Name = Name;
                customer.Email = Email;
                customer.MembershipTypeId = MembershipTypeId;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Formulaire de suppression (GET)
        public IActionResult Delete(int id)
        {
            var customer = _db.Customers.Include(c => c.MembershipType).FirstOrDefault(c => c.Id == id);
            if (customer == null) return NotFound();
            return View(customer);
        }

        // Supprimer un client (POST)
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var customer = _db.Customers.FirstOrDefault(c => c.Id == id);
            if (customer != null)
            {
                _db.Customers.Remove(customer);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}