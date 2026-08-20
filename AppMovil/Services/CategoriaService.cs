using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace AppDeTareas.Services;

public class CategoriaService
{
    private readonly IMongoCollection<CategoriaItem> _categorias;
    public CategoriaService()
    {
        var client = new MongoClient(MongoDbSettings.ConnectionString);
        var database = client.GetDatabase(MongoDbSettings.DatabaseName);
        _categorias = database.GetCollection<CategoriaItem>("categorias");
    }
    public async Task<List<CategoriaItem>> ObtenerTodasAsync() =>
    await _categorias.Find(_ => true).ToListAsync();
    public async Task CrearAsync(CategoriaItem categoria) =>
    await _categorias.InsertOneAsync(categoria);
    public async Task ActualizarAsync(CategoriaItem categoria) =>
    await _categorias.ReplaceOneAsync(c => c.Id == categoria.Id, categoria);
    public async Task EliminarAsync(string id) =>
    await _categorias.DeleteOneAsync(c => c.Id == id);
}

