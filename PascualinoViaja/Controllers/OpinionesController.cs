using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PascualinoViaja.Models;
using PascualinoViaja.Services;

namespace PascualinoViaja.Controllers
{
    public class OpinionesController : Controller
    {
        private readonly IMongoCollection<Opinion> _opinionesCollection;

        public OpinionesController(MongoDBService mongoService)
        {
            _opinionesCollection = mongoService.GetCollection<Opinion>("Opiniones");
        }

        // GET: /Opiniones
        public IActionResult Index()
        {
            var opiniones = _opinionesCollection.Find(_ => true).ToList();
            return View(opiniones);
        }

        // GET: /Opiniones/Details/xxxx
        public IActionResult Details(string id)
        {
            var opinion = _opinionesCollection.Find(o => o.Id == id).FirstOrDefault();
            if (opinion == null) return NotFound();

            return View(opinion);
        }

        // GET: /Opiniones/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Opiniones/Create
        [HttpPost]
        public IActionResult Create(Opinion opinion)
        {
            if (!ModelState.IsValid)
                return View(opinion);

            _opinionesCollection.InsertOne(opinion);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Opiniones/Update/xxxx
        public IActionResult Update(string id)
        {
            var opinion = _opinionesCollection.Find(o => o.Id == id).FirstOrDefault();
            if (opinion == null) return NotFound();

            return View(opinion);
        }

        // POST: /Opiniones/Update
        [HttpPost]
        public IActionResult Update(Opinion opinion)
        {
            if (!ModelState.IsValid)
                return View(opinion);

            _opinionesCollection.ReplaceOne(o => o.Id == opinion.Id, opinion);
            return RedirectToAction(nameof(Index));
        }

        // GET: /Opiniones/Delete/xxxx
        public IActionResult Delete(string id)
        {
            var opinion = _opinionesCollection.Find(o => o.Id == id).FirstOrDefault();
            if (opinion == null) return NotFound();

            return View(opinion);
        }

        // POST: /Opiniones/DeleteConfirmado
        [HttpPost, ActionName("DeleteConfirmado")]
        public IActionResult DeleteConfirmado(string id)
        {
            _opinionesCollection.DeleteOne(o => o.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
