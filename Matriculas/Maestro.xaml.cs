using Matriculas.Data;
using Matriculas.Models;

namespace Matriculas;

public partial class Maestro : ContentPage
{
    Matriculas.Data.Matriculas matriculas;
    public Maestro()
	{
		InitializeComponent();

        matriculas = new Matriculas.Data.Matriculas("matriculas.db");

        CargarMatriculas();
    }
    private void CargarMatriculas()
    {
        List<Matricula> listaMatriculas = matriculas.Leer();

        MatriculasCollectionView.ItemsSource = listaMatriculas;
    }

    private async void cmdBuscar_Clicked(object sender, EventArgs e)
    {
        try
        {
            List<Matricula> listaMatriculas = matriculas.Leer();

            var resultado = listaMatriculas
                .Where(m => m.Estudiante.Contains(
                    EstudianteEntry.Text ?? "",
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            MatriculasCollectionView.ItemsSource = resultado;

            if (resultado.Count == 0)
            {
                await DisplayAlert(
                    "Información",
                    "No se encontraron matrículas",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void cmdNuevo_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MainPage(null));
    }

    private async void MatriculasCollectionView_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        Matricula matriculaSeleccionada =
            e.CurrentSelection.FirstOrDefault() as Matricula;

        if (matriculaSeleccionada != null)
        {
            MatriculasCollectionView.SelectedItem = null;

            await Navigation.PushAsync(
                new MainPage(matriculaSeleccionada));
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        CargarMatriculas();
    }
}