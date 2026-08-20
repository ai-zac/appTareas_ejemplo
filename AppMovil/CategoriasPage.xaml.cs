using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppDeTareas.ViewModels;

namespace AppDeTareas;

public partial class CategoriasPage : ContentPage
{
    private readonly CategoriaViewModel _viewModel;

    public CategoriasPage(CategoriaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
    // Se ejecuta cada vez que esta página se muestra en pantalla,
    // incluyendo cuando se regresa a ella con el botón de retroceso.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarCategoriasAsync();
    }
}