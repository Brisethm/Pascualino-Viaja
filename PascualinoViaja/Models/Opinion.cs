using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace PascualinoViaja.Models
{
    public class Opinion
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonElement("_id")]
        public string? Id { get; set; }

        public int IdOpinion { get; set; }

        public string Nombre { get; set; }

        public int Estrellas { get; set; }
        [BsonElement("Opinion")]
        public string Comentario { get; set; }
    }
}
