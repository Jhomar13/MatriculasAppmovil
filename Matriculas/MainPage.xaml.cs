using Matriculas.Data;
using Matriculas.Models;

namespace Matriculas
{
    public partial class MainPage : ContentPage
    {
        private Matriculas.Data.Matriculas matriculas;
        private Materias materias;
        private int detalleSeleccionadoId = 0;
        public MainPage() : this(null)
        {
        }

        public MainPage(Matricula matricula)
        {
            InitializeComponent();

            matriculas = new Matriculas.Data.Matriculas("matriculas.db");
            materias = new Materias("matriculas.db");

            if (matricula != null)
            {
                // Modo edicion
                IdEntry.Text = matricula.Id.ToString();
                EstudianteEntry.Text = matricula.Estudiante;
                PeriodoEntry.Text = matricula.PeriodoAcademico;

                if (DateTime.TryParse(matricula.Fecha, out DateTime fecha))
                    FechaDatePicker.Date = fecha;

                CargarMaterias(matricula.Id);
            }
            else
            {
                // Modo creacion
                IdEntry.Text = "";
                EstudianteEntry.Text = "";
                PeriodoEntry.Text = "";
                FechaDatePicker.Date = DateTime.Today;
            }
        }

        private void CargarMaterias(int matriculaId)
        {
            List<DetalleMatricula> listaMaterias =
                materias.LeerPorMatricula(matriculaId);

            MateriasCollectionView.ItemsSource = listaMaterias;
        }

        private void MateriasCollectionView_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
        {
            DetalleMatricula detalleSeleccionado =
                e.CurrentSelection.FirstOrDefault() as DetalleMatricula;

            if (detalleSeleccionado != null)
            {
                detalleSeleccionadoId = detalleSeleccionado.Id;

                MateriaEntry.Text = detalleSeleccionado.NombreMateria;
                CreditosEntry.Text = detalleSeleccionado.Creditos.ToString();
                NivelEntry.Text = detalleSeleccionado.Nivel.ToString();
            }
        }
        private async void cmdActualizarMateria_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (detalleSeleccionadoId == 0)
                {
                    await DisplayAlert(
                        "Información",
                        "Primero seleccione una materia",
                        "OK");
                    return;
                }

                bool actualizado = materias.Actualizar(new DetalleMatricula
                {
                    Id = detalleSeleccionadoId,
                    MatriculaId = Convert.ToInt32(IdEntry.Text),
                    NombreMateria = MateriaEntry.Text,
                    Creditos = Convert.ToInt32(CreditosEntry.Text),
                    Nivel = Convert.ToInt32(NivelEntry.Text)
                });

                if (actualizado)
                {
                    CargarMaterias(Convert.ToInt32(IdEntry.Text));

                    detalleSeleccionadoId = 0;
                    MateriasCollectionView.SelectedItem = null;

                    MateriaEntry.Text = "";
                    CreditosEntry.Text = "";
                    NivelEntry.Text = "";

                    await DisplayAlert(
                        "Éxito",
                        "Materia actualizada con éxito",
                        "OK");
                }
                else
                {
                    await DisplayAlert(
                        "Información",
                        "No se pudo actualizar la materia",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al actualizar la materia. " + ex.Message,
                    "OK");
            }
        }
        private async void cmdEliminarMateria_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (detalleSeleccionadoId == 0)
                {
                    await DisplayAlert(
                        "Información",
                        "Primero seleccione una materia",
                        "OK");
                    return;
                }

                bool confirmar = await DisplayAlert(
                    "Confirmar",
                    "¿Desea eliminar esta materia?",
                    "Sí",
                    "No");

                if (!confirmar)
                    return;

                bool eliminado = materias.Eliminar(detalleSeleccionadoId);

                if (eliminado)
                {
                    CargarMaterias(Convert.ToInt32(IdEntry.Text));

                    detalleSeleccionadoId = 0;
                    MateriasCollectionView.SelectedItem = null;

                    MateriaEntry.Text = "";
                    CreditosEntry.Text = "";
                    NivelEntry.Text = "";

                    await DisplayAlert(
                        "Éxito",
                        "Materia eliminada con éxito",
                        "OK");
                }
                else
                {
                    await DisplayAlert(
                        "Información",
                        "No se pudo eliminar la materia",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al eliminar la materia. " + ex.Message,
                    "OK");
            }
        }
        private async void cmdCrear_Clicked(object sender, EventArgs e)
        {
            try
            {
                var nuevaMatricula = matriculas.Insertar(
                    new Matricula
                    {
                        Estudiante = EstudianteEntry.Text,
                        Fecha = FechaDatePicker.Date.Value.ToString("yyyy-MM-dd"),
                        PeriodoAcademico = PeriodoEntry.Text
                    }
                );

                IdEntry.Text = nuevaMatricula.Id.ToString();

                await DisplayAlert(
                    "Éxito",
                    "Matrícula creada con éxito",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al crear la matrícula. " + ex.Message,
                    "OK");
            }
        }


        private async void cmdLeer_Clicked(object sender, EventArgs e)
        {
            try
            {
                Matricula matricula =
                    matriculas.LeerPorId(Convert.ToInt32(IdEntry.Text));

                if (matricula != null)
                {
                    EstudianteEntry.Text = matricula.Estudiante;
                    PeriodoEntry.Text = matricula.PeriodoAcademico;

                    if (DateTime.TryParse(matricula.Fecha, out DateTime fecha))
                        FechaDatePicker.Date = fecha;

                    CargarMaterias(matricula.Id);
                }
                else
                {
                    await DisplayAlert(
                        "Información",
                        "Matrícula no encontrada",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al leer la matrícula. " + ex.Message,
                    "OK");
            }
        }

        private async void cmdActualizar_Clicked(object sender, EventArgs e)
        {
            try
            {
                bool actualizado = matriculas.Actualizar(new Matricula
                {
                    Id = Convert.ToInt32(IdEntry.Text),
                    Estudiante = EstudianteEntry.Text,
                    Fecha = FechaDatePicker.Date.Value.ToString("yyyy-MM-dd"),
                    PeriodoAcademico = PeriodoEntry.Text
                });

                if (actualizado)
                {
                    await DisplayAlert(
                        "Éxito",
                        "Matrícula actualizada con éxito",
                        "OK");
                }
                else
                {
                    await DisplayAlert(
                        "Información",
                        "No se pudo actualizar la matrícula",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al actualizar la matrícula. " + ex.Message,
                    "OK");
            }
        }

        private async void cmdBorrar_Clicked(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(IdEntry.Text);

                bool confirmar = await DisplayAlert(
                    "Confirmar",
                    "¿Desea eliminar esta matrícula?",
                    "Sí",
                    "No");

                if (!confirmar)
                    return;

                bool eliminado = matriculas.Eliminar(id);

                if (eliminado)
                {
                    IdEntry.Text = "";
                    EstudianteEntry.Text = "";
                    PeriodoEntry.Text = "";
                    FechaDatePicker.Date = DateTime.Today;
                    MateriasCollectionView.ItemsSource = null;

                    await DisplayAlert(
                        "Éxito",
                        "Matrícula eliminada con éxito",
                        "OK");
                }
                else
                {
                    await DisplayAlert(
                        "Información",
                        "No se pudo eliminar la matrícula",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al eliminar la matrícula. " + ex.Message,
                    "OK");
            }
        }

        private async void cmdAgregarMateria_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(IdEntry.Text))
                {
                    await DisplayAlert(
                        "Información",
                        "Primero debe registrar la matrícula",
                        "OK");

                    return;
                }

                var nuevaMateria = materias.Insertar(
                    new DetalleMatricula
                    {
                        MatriculaId = Convert.ToInt32(IdEntry.Text),
                        NombreMateria = MateriaEntry.Text,
                        Creditos = Convert.ToInt32(CreditosEntry.Text),
                        Nivel = Convert.ToInt32(NivelEntry.Text)
                    }
                );

                CargarMaterias(nuevaMateria.MatriculaId);
                detalleSeleccionadoId = 0;
                MateriasCollectionView.SelectedItem = null;

                MateriaEntry.Text = "";
                CreditosEntry.Text = "";
                NivelEntry.Text = "";

                await DisplayAlert(
                    "Éxito",
                    "Materia agregada correctamente",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Error al agregar la materia. " + ex.Message,
                    "OK");
            }
        }

        private async void cmdVolver_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
