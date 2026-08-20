using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Threading.Tasks;

namespace AppDeTareas;

public  class TareaItem
{

    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }
    [BsonElement("nombre")]
    public string Nombre { get; set; } = string.Empty;
    [BsonElement("completada")]
    public bool Completada { get; set; }
    [BsonElement("categoriaId")]
    [BsonRepresentation(BsonType.ObjectId)]
    public string CategoriaId { get; set; } = string.Empty;
    [BsonElement("fechaCreacion")]
    public DateTime FechaCreacion { get; set; } = DateTime.Now;
}

