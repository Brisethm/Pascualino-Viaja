using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PascualinoViaja.Models
{
    public class Reserva
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        public int IdReserva { get; set; }

        public int IdDestino { get; set; }

        public string Nombre { get; set; }

        public string Telefono { get; set; }

        public string Correo { get; set; }
    }
}
