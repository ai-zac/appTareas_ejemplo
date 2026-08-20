using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AppDeTareas.Services;

namespace AppDeTareas.ViewModels;

public class CategoriaViewModel
{
    private readonly CategoriaService _categoriaService;
    public ObservableCollection<CategoriaItem> Categorias { get; set; } = new();
    public ObservableCollection<GrupoTareas> CategoriasAgrupadas { get; set; } = new();

    private string nuevoNombre = string.Empty;
    private string nuevaDescripcion = string.Empty;

    public string NuevaNombre
    {
        get => nuevoNombre;
        set { nuevoNombre = value; OnPropertyChanged(); }
    }
    public string NuevaDescripcion
    {
        get => nuevaDescripcion;
        set { nuevaDescripcion = value; OnPropertyChanged(); }
    }

    private CategoriaItem? categoriaSeleccionada;
    public CategoriaItem? CategoriaSeleccionada
    {
        get => categoriaSeleccionada;
        set { categoriaSeleccionada = value; OnPropertyChanged(); }
    }

    public ICommand AgregarCategoriaCommand { get; }
    public ICommand EliminarCategoriaCommand { get; }
    public ICommand CambiarEstadoCommand { get; }
    public CategoriaViewModel(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
        AgregarCategoriaCommand = new Command(async () => await AgregarCategoriaAsync());
        EliminarCategoriaCommand = new Command<CategoriaItem>(async (t) => await
       EliminarCategoriaAsync(t));
        CambiarEstadoCommand = new Command<CategoriaItem>(async (t) => await
       CambiarEstadoAsync(t));
    }

    public async Task CargarCategoriasAsync()
    {
        var categorias = await _categoriaService.ObtenerTodasAsync();
        Categorias.Clear();
        foreach (var categoria in categorias)
            Categorias.Add(categoria);
        if (CategoriaSeleccionada is null && Categorias.Count > 0)
            CategoriaSeleccionada = Categorias[0];
    }

    private async Task AgregarCategoriaAsync()
    {
        if (string.IsNullOrWhiteSpace(NuevaNombre))
            return;
        if (string.IsNullOrWhiteSpace(NuevaDescripcion))
            return;
        var categoria = new CategoriaItem
        {
            Nombre = NuevaNombre,
            Descripcion = NuevaDescripcion,
        };
        await _categoriaService.CrearAsync(categoria);
        Categorias.Add(categoria);
        NuevaDescripcion = NuevaNombre = string.Empty;
    }

    private async Task EliminarCategoriaAsync(CategoriaItem categoria)
    {
        if (categoria.Id is null) return;
        await _categoriaService.EliminarAsync(categoria.Id);
        Categorias.Remove(categoria);
    }

    private async Task CambiarEstadoAsync(CategoriaItem categoria)
    {
        await _categoriaService.ActualizarAsync(categoria);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
