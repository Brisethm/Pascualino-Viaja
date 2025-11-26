using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PascualinoViaja.Models;
using PascualinoViaja.Services;

namespace PascualinoViaja.Controllers
{
    public class DestinosController : Controller
    {
        private readonly IMongoCollection<Destino> _destinosCollection;

        public DestinosController(MongoDBService mongoService)
        {
            _destinosCollection = mongoService.GetCollection<Destino>("Destinos");
        }

        // GET: /Destinos
        public IActionResult Index()
        {
            var destinos = _destinosCollection.Find(_ => true).ToList();
            return View(destinos);
        }

        // GET: /Destinos/Details/{id}
        public IActionResult Details(string id)
        {
            var destino = _destinosCollection.Find(d => d.Id == id).FirstOrDefault();
            if (destino == null) return NotFound();

            return View(destino);
        }

        // GET: /Destinos/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Destinos/Create
        [HttpPost]
        public IActionResult Create(Destino destino)
        {
            if (!ModelState.IsValid)
                return View(destino);

            _destinosCollection.InsertOne(destino);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Destinos/Update/{id}
        public IActionResult Update(string id)
        {
            var destino = _destinosCollection.Find(d => d.Id == id).FirstOrDefault();
            if (destino == null) return NotFound();

            // Vista Update.cshtml
            return View("Update", destino);
        }

        // POST: /Destinos/Update
        [HttpPost]
        public IActionResult Update(Destino destino)
        {
            if (!ModelState.IsValid)
                return View("Update", destino);

            _destinosCollection.ReplaceOne(d => d.Id == destino.Id, destino);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Destinos/Delete/{id}
        public IActionResult Delete(string id)
        {
            var destino = _destinosCollection.Find(d => d.Id == id).FirstOrDefault();
            if (destino == null) return NotFound();

            return View(destino);
        }

        // POST: /Destinos/DeleteConfirmado
        [HttpPost, ActionName("DeleteConfirmado")]
        public IActionResult DeleteConfirmado(string id)
        {
            _destinosCollection.DeleteOne(d => d.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}