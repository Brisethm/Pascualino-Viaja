using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PascualinoViaja.Models;
using PascualinoViaja.Services;

namespace PascualinoViaja.Controllers
{
    public class ActividadesController : Controller
    {
        private readonly IMongoCollection<Actividad> _actividadesCollection;

        public ActividadesController(MongoDBService mongoService)
        {
            _actividadesCollection = mongoService.GetCollection<Actividad>("Actividades");
        }

        // GET: /Actividades
        public IActionResult Index()
        {
            var actividades = _actividadesCollection.Find(_ => true).ToList();
            return View(actividades);
        }

        // GET: /Actividades/Details/{id}
        public IActionResult Details(string id)
        {
            var actividad = _actividadesCollection.Find(a => a.Id == id).FirstOrDefault();
            if (actividad == null) return NotFound();

            return View(actividad);
        }

        // GET: /Actividades/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Actividades/Create
        [HttpPost]
        public IActionResult Create(Actividad actividad)
        {
            if (!ModelState.IsValid)
                return View(actividad);

            _actividadesCollection.InsertOne(actividad);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Actividades/Update/{id}
        public IActionResult Update(string id)
        {
            var actividad = _actividadesCollection.Find(a => a.Id == id).FirstOrDefault();
            if (actividad == null) return NotFound();

            return View("Update", actividad);
        }

        // POST: /Actividades/Update
        [HttpPost]
        public IActionResult Update(Actividad actividad)
        {
            if (!ModelState.IsValid)
                return View("Update", actividad);

            _actividadesCollection.ReplaceOne(a => a.Id == actividad.Id, actividad);

            return RedirectToAction(nameof(Index));
        }

        // GET: /Actividades/Delete/{id}
        public IActionResult Delete(string id)
        {
            var actividad = _actividadesCollection.Find(a => a.Id == id).FirstOrDefault();
            if (actividad == null) return NotFound();

            return View(actividad);
        }

        // POST: /Actividades/DeleteConfirmado
        [HttpPost, ActionName("DeleteConfirmado")]
        public IActionResult DeleteConfirmado(string id)
        {
            _actividadesCollection.DeleteOne(a => a.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
