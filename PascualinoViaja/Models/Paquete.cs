using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PascualinoViaja.Models
{
    public class Paquete
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        public int IdPaquete { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public double Precio { get; set; }
    }
}
