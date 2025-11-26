using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PascualinoViaja.Models
{
    public class Actividad
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        public int IdActividad { get; set; }

        public string Nombre { get; set; }

        public string Descripcion { get; set; }

        public int Precio { get; set; }
    }
}
