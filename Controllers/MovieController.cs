using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using TP1.Data;
using Microsoft.EntityFrameworkCore;

namespace TP1.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;

        public MovieController(ApplicationDbContext db)
        {
            _db = db;
        }

        // ========== INDEX ==========
        public IActionResult Index()
        {
            var movies = _db.Movies.ToList();
            return View(movies);
        }

        // ========== DETAILS ==========
        public IActionResult Details(int id)
        {
            var movie = _db.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // ========== CREATE (GET) ==========
        public IActionResult Create()
        {
            return View();
        }

        // ========== CREATE (POST) ==========
        [HttpPost]
        public IActionResult Create(string Name)
        {
            if (!string.IsNullOrEmpty(Name))
            {
                Movie movie = new Movie { Name = Name };
                _db.Movies.Add(movie);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ========== EDIT (GET) ==========
        public IActionResult Edit(int id)
        {
            var movie = _db.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // ========== EDIT (POST) ==========
        [HttpPost]
        public IActionResult Edit(int id, string Name)
        {
            var movie = _db.Movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                movie.Name = Name;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // ========== DELETE (GET) ==========
        public IActionResult Delete(int id)   // ← GET : Affiche la confirmation
        {
            var movie = _db.Movies.FirstOrDefault(m => m.Id == id);
            if (movie == null) return NotFound();
            return View(movie);
        }

        // ========== DELETE (POST) ==========
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)   // ← POST : Supprime (nom différent !)
        {
            var movie = _db.Movies.FirstOrDefault(m => m.Id == id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}