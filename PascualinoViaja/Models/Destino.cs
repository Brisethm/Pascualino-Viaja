using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PascualinoViaja.Models
{
    public class Destino
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }


        public int IdDestino { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public bool AplicaHotel { get; set; }

        public string? Hotel { get; set; }

        public double Precio { get; set; }
    }
}
