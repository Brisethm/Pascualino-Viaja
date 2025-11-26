using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PascualinoViaja.Models;
using PascualinoViaja.Services;

namespace PascualinoViaja.Controllers
{
    public class PaquetesController : Controller
    {
        private readonly IMongoCollection<Paquete> _paquetesCollection;

        public PaquetesController(MongoDBService mongoService)
        {
            _paquetesCollection = mongoService.GetCollection<Paquete>("Paquetes");
        }

        // GET: /Paquetes
        public IActionResult Index()
        {
            var paquetes = _paquetesCollection.Find(_ => true).ToList();
            return View(paquetes);
        }

        // GET: /Paquetes/Details/xxxx
        public IActionResult Details(string id)
        {
            var paquete = _paquetesCollection.Find(p => p.Id == id).FirstOrDefault();
            if (paquete == null) return NotFound();

            return View(paquete);
        }

        // GET: /Paquetes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Paquetes/Create
        [HttpPost]
        public IActionResult Create(Paquete paquete)
        {
            if (!ModelState.IsValid)
                return View(paquete);

            _paquetesCollection.InsertOne(paquete);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Paquetes/Update/xxxx
        public IActionResult Update(string id)
        {
            var paquete = _paquetesCollection.Find(p => p.Id == id).FirstOrDefault();
            if (paquete == null) return NotFound();

            return View(paquete);
        }

        // POST: /Paquetes/Update
        [HttpPost]
        public IActionResult Update(Paquete paquete)
        {
            if (!ModelState.IsValid)
                return View(paquete);

            _paquetesCollection.ReplaceOne(p => p.Id == paquete.Id, paquete);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Paquetes/Delete/xxxx
        public IActionResult Delete(string id)
        {
            var paquete = _paquetesCollection.Find(p => p.Id == id).FirstOrDefault();
            if (paquete == null) return NotFound();

            return View(paquete);
        }

        // POST: /Paquetes/DeleteConfirmado
        [HttpPost, ActionName("DeleteConfirmado")]
        public IActionResult DeleteConfirmado(string id)
        {
            _paquetesCollection.DeleteOne(p => p.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
