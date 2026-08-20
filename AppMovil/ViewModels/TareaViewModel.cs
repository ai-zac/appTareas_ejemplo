using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices; 
using System.Windows.Input;
using System.Collections.ObjectModel; 
using System.Threading.Tasks;
using AppDeTareas.Services;

namespace AppDeTareas.ViewModels;

public class TareaViewModel : INotifyPropertyChanged
{
    private readonly TareaService _tareaService;
    private readonly CategoriaService _categoriaService;
    public ObservableCollection<TareaItem> Tareas { get; set; } = new();
    public ObservableCollection<CategoriaItem> Categorias { get; set; } = new();
    public ObservableCollection<GrupoTareas> TareasAgrupadas { get; set; } = new();

    private string nuevaTarea = string.Empty;
    public string NuevaTarea
    {
        get => nuevaTarea;
        set { nuevaTarea = value; OnPropertyChanged(); }
    }

    private CategoriaItem? categoriaSeleccionada;
    public CategoriaItem? CategoriaSeleccionada
    {
        get => categoriaSeleccionada;
        set { categoriaSeleccionada = value; OnPropertyChanged(); }
    }

    public ICommand AgregarTareaCommand { get; }
    public ICommand EliminarTareaCommand { get; }
    public ICommand CambiarEstadoCommand { get; }
    public TareaViewModel(TareaService tareaService, CategoriaService categoriaService)
    {
        _tareaService = tareaService;
        _categoriaService = categoriaService;
        AgregarTareaCommand = new Command(async () => await AgregarTareaAsync());
        EliminarTareaCommand = new Command<TareaItem>(async (t) => await
       EliminarTareaAsync(t));
        CambiarEstadoCommand = new Command<TareaItem>(async (t) => await
       CambiarEstadoAsync(t));
    }

    public async Task CargarDatosAsync()
    {
        var categorias = await _categoriaService.ObtenerTodasAsync();
        Categorias.Clear();
        foreach (var categoria in categorias)
            Categorias.Add(categoria);
        if (CategoriaSeleccionada is null && Categorias.Count > 0)
            CategoriaSeleccionada = Categorias[0];
        var tareas = await _tareaService.ObtenerTodasAsync();
        Tareas.Clear();
        foreach (var tarea in tareas)
            Tareas.Add(tarea);
        AgruparTareas();
    }

    private void AgruparTareas()
    {
        TareasAgrupadas.Clear();
        foreach (var categoria in Categorias)
        {
            var tareasDeEstaCategoria = Tareas.Where(t => t.CategoriaId == categoria.Id);
            TareasAgrupadas.Add(new GrupoTareas(categoria.Nombre, categoria.Color, tareasDeEstaCategoria));
        }
    }

    private async Task AgregarTareaAsync()
    {
        if (string.IsNullOrWhiteSpace(NuevaTarea) || CategoriaSeleccionada?.Id is null)
            return;
        var tarea = new TareaItem
        {
            Nombre = NuevaTarea,
            Completada = false,
            CategoriaId = CategoriaSeleccionada.Id,
            FechaCreacion = DateTime.Now,
        };
        await _tareaService.CrearAsync(tarea);
        Tareas.Add(tarea);
        AgruparTareas();
        NuevaTarea = string.Empty;
    }

    private async Task EliminarTareaAsync(TareaItem tarea)
    {
        if (tarea.Id is null) return;
        await _tareaService.EliminarAsync(tarea.Id);
        Tareas.Remove(tarea);
        AgruparTareas();
    }

    private async Task CambiarEstadoAsync(TareaItem tarea)
    {
        await _tareaService.ActualizarAsync(tarea);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
public class GrupoTareas : ObservableCollection<TareaItem>
{
    public string NombreCategoria { get; }
    public string Color { get; }
    public GrupoTareas(string nombreCategoria, string color, IEnumerable<TareaItem> tareas) : base(tareas)
    {
        NombreCategoria = nombreCategoria;
        Color = color;
    }
}

