using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
namespace AppDeTareas.Services;
public class TareaService
{
    private readonly IMongoCollection<TareaItem> _tareas;
    public TareaService()
    {
        var client = new MongoClient(MongoDbSettings.ConnectionString);
        var database = client.GetDatabase(MongoDbSettings.DatabaseName);
        _tareas = database.GetCollection<TareaItem>("tareas");
    }
    public async Task<List<TareaItem>> ObtenerTodasAsync() =>
    await _tareas.Find(_ => true).ToListAsync();
    public async Task<List<TareaItem>> ObtenerPorCategoriaAsync(string categoriaId) =>
    await _tareas.Find(t => t.CategoriaId == categoriaId).ToListAsync();
    public async Task CrearAsync(TareaItem tarea) =>
    await _tareas.InsertOneAsync(tarea);
    public async Task ActualizarAsync(TareaItem tarea) =>
    await _tareas.ReplaceOneAsync(t => t.Id == tarea.Id, tarea);
    public async Task EliminarAsync(string id) =>
    await _tareas.DeleteOneAsync(t => t.Id == id);
}