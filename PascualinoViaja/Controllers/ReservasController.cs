using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using PascualinoViaja.Models;
using PascualinoViaja.Services;

namespace PascualinoViaja.Controllers
{
    public class ReservasController : Controller
    {
        private readonly IMongoCollection<Reserva> _reservasCollection;

        public ReservasController(MongoDBService mongoService)
        {
            _reservasCollection = mongoService.GetCollection<Reserva>("Reservas");
        }

        // GET: /Reservas
        public IActionResult Index()
        {
            var reservas = _reservasCollection.Find(_ => true).ToList();
            return View(reservas);
        }

        // GET: /Reservas/Details/xxxx
        public IActionResult Details(string id)
        {
            var reserva = _reservasCollection.Find(r => r.Id == id).FirstOrDefault();
            if (reserva == null) return NotFound();

            return View(reserva);
        }

        // GET: /Reservas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Reservas/Create
        [HttpPost]
        public IActionResult Create(Reserva reserva)
        {
            if (!ModelState.IsValid)
                return View(reserva);

            _reservasCollection.InsertOne(reserva);
            return RedirectToAction(nameof(Index));
        }

            // GET: /Reservas/Update/xxxx
        public IActionResult Update(string id)
        {
            var reserva = _reservasCollection.Find(r => r.Id == id).FirstOrDefault();
            if (reserva == null) return NotFound();

            return View(reserva);
        }

        // POST: /Reservas/Update
        [HttpPost]
        public IActionResult Update(Reserva reserva)
        {
            if (!ModelState.IsValid)
                return View(reserva);

            _reservasCollection.ReplaceOne(r => r.Id == reserva.Id, reserva);
            return RedirectToAction(nameof(Index));
        }


        // GET: /Reservas/Delete/xxxx
        public IActionResult Delete(string id)
        {
            var reserva = _reservasCollection.Find(r => r.Id == id).FirstOrDefault();
            if (reserva == null) return NotFound();

            return View(reserva);
        }

        // POST: /Reservas/DeleteConfirmado
        [HttpPost, ActionName("DeleteConfirmado")]
        public IActionResult DeleteConfirmado(string id)
        {
            _reservasCollection.DeleteOne(r => r.Id == id);
            return RedirectToAction(nameof(Index));
        }
    }
}
