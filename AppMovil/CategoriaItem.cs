using MongoDB.Bson; 
using MongoDB.Bson.Serialization.Attributes;

namespace AppDeTareas;

public class CategoriaItem
{

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("nombre")]
    public string Nombre { get; set; } = string.Empty;
    [BsonElement("descripcion")]
    public string Descripcion { get; set; } = string.Empty;
    [BsonElement("color")]
    public string Color { get; set; } = "#028090";

}

