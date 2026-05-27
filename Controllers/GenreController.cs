using Microsoft.AspNetCore.Mvc;
using TP1.Models;
using System.Linq;
using TP1.Data;
using TP1.Services;


namespace TP1.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // Liste des genres
        public IActionResult Index()
        {
            var genres = _db.Genres.ToList();
            return View(genres);
        }

        // Formulaire d'ajout
        public IActionResult Create()
        {
            return View();
        }

        // Ajouter un genre (POST)
        [HttpPost]
        public IActionResult Create(string Name)
        {
            if (!string.IsNullOrEmpty(Name))
            {
                Genre genre = new Genre { Name = Name };
                _db.Genres.Add(genre);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Formulaire de modification (GET)
        public IActionResult Edit(int id)
        {
            var genre = _db.Genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        // Modifier un genre (POST)
        [HttpPost]
        public IActionResult Edit(int id, string Name)
        {
            var genre = _db.Genres.FirstOrDefault(g => g.Id == id);
            if (genre != null)
            {
                genre.Name = Name;
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // Formulaire de suppression (GET)
        public IActionResult Delete(int id)
        {
            var genre = _db.Genres.FirstOrDefault(g => g.Id == id);
            if (genre == null) return NotFound();
            return View(genre);
        }

        // Supprimer un genre (POST)
        [HttpPost]
        public IActionResult DeleteConf(int id)
        {
            var genre = _db.Genres.FirstOrDefault(g => g.Id == id);
            if (genre != null)
            {
                _db.Genres.Remove(genre);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}