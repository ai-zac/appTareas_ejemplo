using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AppDeTareas.ViewModels;

namespace AppDeTareas;

public partial class MainPage : ContentPage
{
    private readonly TareaViewModel _viewModel;
    private readonly CategoriasPage _categoriasPage;

    public MainPage(TareaViewModel viewModel, CategoriasPage categoriasPage)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _categoriasPage = categoriasPage;
        BindingContext = _viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarDatosAsync();
    }
    private void OnTareaCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is TareaItem tarea)
        {
            if (_viewModel.CambiarEstadoCommand.CanExecute(tarea))
                _viewModel.CambiarEstadoCommand.Execute(tarea);
        }
    }
    private async void OnGestionarCategoriasClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(_categoriasPage);
    }

}


