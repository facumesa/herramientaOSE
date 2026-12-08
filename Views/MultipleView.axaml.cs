using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using PinguiPro.Models;
using PinguiPro.Services;
using System.Threading;
using Avalonia.Media;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Input.Platform;

namespace PinguiPro.Views;

public partial class MultipleView : UserControl
{
    private readonly EquipoService _equipoService = new();
    private readonly AccionesService _accionesService = new();
    public event Action<string>? SolicitarConsultaIndividual;

    private readonly ObservableCollection<EquipoResultado>
        _resultados = new();

    private bool _consultando = false;

    public MultipleView()
    {
        InitializeComponent();

        dgResultados.ItemsSource = _resultados;

        _resultados.CollectionChanged += (_, _) =>
        {
            ActualizarVistaResultados();
        };

        ActualizarVistaResultados();
    }

    private void ActualizarVistaResultados()
    {
        bool hayResultados = _resultados.Count > 0;

        panelSinResultados.IsVisible = !hayResultados;
        dgResultados.IsVisible = hayResultados;
    }

    private async void BtnConsultarTodos_Click(
        object? sender, RoutedEventArgs e)
    {
        await ConsultarTodosAsync();
    }

    private async Task ConsultarTodosAsync()
    {
        if (_consultando)
            return;

        string entrada = txtEquiposMultiple.Text ?? "";

        var equipos = entrada
            .Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries)
            .Select(e => _equipoService.NormalizarEquipo(e))
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        if (equipos.Length == 0)
        {
            txtBarraEstado.Text = "Ingresá al menos un equipo";
            txtEquiposMultiple.Focus();
            return;
        }

        _consultando = true;

        _resultados.Clear();

        btnConsultarTodos.IsEnabled = false;
        btnLimpiar.IsEnabled = false;
        txtEquiposMultiple.IsEnabled = false;

        btnConsultarTodos.Content = "Consultando...";

        int completados = 0;
        pbConsultas.Maximum = equipos.Length;
        pbConsultas.Value = 0;
        pbConsultas.IsVisible = true;
        pbConsultas.Foreground = Brush.Parse("#2563EB");

        txtPorcentaje.Text = "0%";
        txtPorcentaje.IsVisible = true;

        elProgreso.Fill = Brush.Parse("#60A5FA");

        try
        {
            using var semaforo = new SemaphoreSlim(
    SettingsService.Actual.ConsultasSimultaneas);

            var tareas = equipos.Select(async equipo =>
            {
                await semaforo.WaitAsync();

                try
                {
                    var resultado = await _equipoService
                        .ConsultarEquipoAsync(equipo);

                    _resultados.Add(resultado);
                }
                catch
                {
                    _resultados.Add(new EquipoResultado
                    {
                        Equipo = equipo,
                        Estado = "Error",
                        IP = "-",
                        Usuario = "-",
                        OU = "-",
                        DNS = "-"
                    });
                }
                finally
                {
                    completados++;

                    pbConsultas.Value = completados;

                    txtPorcentaje.Text =
                        $"{completados * 100 / equipos.Length}%";

                    txtBarraEstado.Text =
                        $"Consultando equipos... " +
                        $"{completados}/{equipos.Length}";

                    semaforo.Release();
                }
            }).ToArray();

            await Task.WhenAll(tareas);

            pbConsultas.Foreground = Brush.Parse("#4ADE80");
            elProgreso.Fill = Brush.Parse("#4ADE80");

            txtBarraEstado.Text =
                $"Consulta finalizada. " +
                $"{completados} equipos consultados.";
        }
        finally
        {
            _consultando = false;

            btnConsultarTodos.IsEnabled = true;
            btnLimpiar.IsEnabled = true;
            txtEquiposMultiple.IsEnabled = true;

            btnConsultarTodos.Content = "Consultar todos";
        }
    }

    private void BtnLimpiar_Click(
        object? sender, RoutedEventArgs e)
    {
        if (_consultando)
            return;

        txtEquiposMultiple.Clear();
        _resultados.Clear();

        pbConsultas.Value = 0;
        pbConsultas.IsVisible = false;

        txtPorcentaje.Text = "0%";
        txtPorcentaje.IsVisible = false;

        elProgreso.Fill = Brush.Parse("#4ADE80");

        txtBarraEstado.Text = "Listo para consultar";

        txtEquiposMultiple.Focus();
    }
    private void DgResultados_PointerPressed(
    object? sender, PointerPressedEventArgs e)
    {
        var punto = e.GetCurrentPoint(dgResultados);

        if (!punto.Properties.IsRightButtonPressed)
            return;

        if (e.Source is Avalonia.Visual visual)
        {
            var fila = visual as DataGridRow
                ?? visual.FindAncestorOfType<DataGridRow>();

            dgResultados.SelectedItem = fila?.DataContext;
        }
    }
    private EquipoResultado? ObtenerEquipoSeleccionado()
    {
        return dgResultados.SelectedItem as EquipoResultado;
    }

    private void EjecutarAccion(Action<string> accion)
    {
        var resultado = ObtenerEquipoSeleccionado();

        if (resultado == null)
            return;

        if (resultado.Estado != "En línea")
        {
            txtBarraEstado.Text =
                "El equipo seleccionado no está en línea.";

            return;
        }

        try
        {
            accion(resultado.Equipo);
        }
        catch (Exception ex)
        {
            txtBarraEstado.Text = $"Error: {ex.Message}";
        }
    }
    private void MenuRDP_Click(
    object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirRDP);
    }

    private void MenuCarpeta_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirCarpeta);
    }

    private void MenuCMD_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirCMD);
    }

    private void MenuPsExec_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirPsExec);
    }

    private void MenuPowerShell_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirPowerShell);
    }

    private void MenuQueryUser_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirQueryUser);
    }

    private async void MenuCopiarNombre_Click(
    object? sender, RoutedEventArgs e)
    {
        var resultado = ObtenerEquipoSeleccionado();

        if (resultado == null)
            return;

        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

            if (clipboard == null)
                return;

            await clipboard.SetTextAsync(resultado.Equipo);

            txtBarraEstado.Text =
                $"{resultado.Equipo} copiado al portapapeles.";
        }
        catch (Exception ex)
        {
            txtBarraEstado.Text = $"Error: {ex.Message}";
        }
    }

    private void MenuReconsultar_Click(
    object? sender, RoutedEventArgs e)
    {
        var resultado = ObtenerEquipoSeleccionado();

        if (resultado == null)
            return;

        SolicitarConsultaIndividual?.Invoke(resultado.Equipo);
    }

    private async void MenuCopiarIP_Click(
    object? sender, RoutedEventArgs e)
    {
        var resultado = ObtenerEquipoSeleccionado();

        if (resultado == null)
            return;

        if (!System.Net.IPAddress.TryParse(resultado.IP, out _))
        {
            txtBarraEstado.Text =
                "El equipo no tiene una IP disponible.";

            return;
        }

        try
        {
            var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;

            if (clipboard == null)
                return;

            await clipboard.SetTextAsync(resultado.IP);

            txtBarraEstado.Text =
                $"{resultado.IP} copiada al portapapeles.";
        }
        catch (Exception ex)
        {
            txtBarraEstado.Text = $"Error: {ex.Message}";
        }
    }
}