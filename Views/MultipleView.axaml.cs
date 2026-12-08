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
using Avalonia.Platform.Storage;
using System.IO;

namespace PinguiPro.Views;

public partial class MultipleView : UserControl
{
    private readonly EquipoService _equipoService = new();
    private readonly AccionesService _accionesService = new();
    public event Action<string>? SolicitarConsultaIndividual;

    private readonly ObservableCollection<EquipoResultado>
        _resultados = new();

    private bool _consultando = false;
    private readonly ExportacionService _exportacionService = new();

    private readonly ObservableCollection<EquipoResultado>
        _resultadosFiltrados = new();

    private string _filtroActual = "Todos";

    private bool _exportando = false;

    public MultipleView()
    {
        InitializeComponent();

        dgResultados.ItemsSource = _resultadosFiltrados;

        btnFiltroTodos.Click += Filtro_Click;
        btnFiltroEnLinea.Click += Filtro_Click;
        btnFiltroSinConexion.Click += Filtro_Click;
        btnFiltroSinDNS.Click += Filtro_Click;
        btnFiltroNoExiste.Click += Filtro_Click;
        btnFiltroOtros.Click += Filtro_Click;

        btnExportarCsv.Click += BtnExportarCsv_Click;

        _resultados.CollectionChanged += (_, _) =>
        {
            ActualizarVistaResultados();
        };

        ActualizarVistaResultados();
    }

    private void ActualizarVistaResultados()
    {
        // Actualizar contadores.
        txtCantidadTodos.Text =
            _resultados.Count.ToString();

        txtCantidadEnLinea.Text =
            _resultados.Count(r => r.Estado == "En línea").ToString();

        txtCantidadSinConexion.Text =
            _resultados.Count(r => r.Estado == "Sin conexión").ToString();

        txtCantidadSinDNS.Text =
            _resultados.Count(r => r.Estado == "Sin DNS").ToString();

        txtCantidadNoExiste.Text =
            _resultados.Count(r => r.Estado == "No existe").ToString();

        txtCantidadOtros.Text =
            _resultados.Count(r => EsOtroEstado(r.Estado)).ToString();

        // Aplicar el filtro seleccionado.
        AplicarFiltro();
    }

    private bool EsOtroEstado(string estado)
    {
        return estado != "En línea"
            && estado != "Sin conexión"
            && estado != "Sin DNS"
            && estado != "No existe";
    }

    private void AplicarFiltro()
    {
        var filtrados = _resultados.Where(r =>
            _filtroActual switch
            {
                "Todos" => true,
                "Otros" => EsOtroEstado(r.Estado),
                _ => r.Estado == _filtroActual
            }).ToArray();

        // Quitar únicamente los resultados que ya no coinciden.
        for (int i = _resultadosFiltrados.Count - 1; i >= 0; i--)
        {
            if (!filtrados.Contains(_resultadosFiltrados[i]))
            {
                _resultadosFiltrados.RemoveAt(i);
            }
        }

        // Incorporar los nuevos resultados.
        foreach (var resultado in filtrados)
        {
            if (!_resultadosFiltrados.Contains(resultado))
            {
                _resultadosFiltrados.Add(resultado);
            }
        }

        bool hayResultados = _resultadosFiltrados.Count > 0;

        panelSinResultados.IsVisible = !hayResultados;
        dgResultados.IsVisible = hayResultados;

        btnExportarCsv.IsEnabled =
            hayResultados && !_consultando && !_exportando;

        txtResultadosVisibles.Text =
            $"Mostrando {_resultadosFiltrados.Count} " +
            $"de {_resultados.Count} equipos";
    }

    private void Filtro_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button boton &&
            boton.Tag is string filtro)
        {
            SeleccionarFiltro(filtro);
        }
    }

    private void SeleccionarFiltro(string filtro)
    {
        _filtroActual = filtro;

        Button[] botones =
        {
        btnFiltroTodos,
        btnFiltroEnLinea,
        btnFiltroSinConexion,
        btnFiltroSinDNS,
        btnFiltroNoExiste,
        btnFiltroOtros
    };

        foreach (var boton in botones)
        {
            boton.Classes.Remove("activo");

            if (boton.Tag?.ToString() == filtro)
            {
                boton.Classes.Add("activo");
            }
        }

        AplicarFiltro();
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

        SeleccionarFiltro("Todos");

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
            ActualizarVistaResultados();
        }
    }

    private void BtnLimpiar_Click(
        object? sender, RoutedEventArgs e)
    {
        if (_consultando)
            return;

        txtEquiposMultiple.Clear();
        _resultados.Clear();
        SeleccionarFiltro("Todos");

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

    private async void BtnExportarCsv_Click(
    object? sender, RoutedEventArgs e)
    {
        if (_consultando || _exportando ||
            _resultadosFiltrados.Count == 0)
            return;

        var topLevel = TopLevel.GetTopLevel(this);

        if (topLevel == null)
            return;

        // Capturar los resultados del filtro actual.
        var resultados = _resultadosFiltrados.ToArray();

        _exportando = true;
        btnExportarCsv.IsEnabled = false;

        try
        {
            var archivo = await topLevel.StorageProvider
                .SaveFilePickerAsync(new FilePickerSaveOptions
                {
                    Title = "Exportar resultados",

                    SuggestedFileName =
                        $"PinguiPro_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.csv",

                    DefaultExtension = "csv",

                    ShowOverwritePrompt = true,

                    FileTypeChoices = new[]
                    {
                    new FilePickerFileType("Archivo CSV")
                    {
                        Patterns = new[] { "*.csv" }
                    }
                    }
                });

            if (archivo == null)
                return;

            await using var stream = await archivo.OpenWriteAsync();

            if (stream.CanSeek)
            {
                stream.SetLength(0);
            }

            await _exportacionService.ExportarCsvAsync(
                stream,
                resultados);

            txtBarraEstado.Text =
                $"{resultados.Length} equipos exportados correctamente.";
        }
        catch (Exception ex)
        {
            txtBarraEstado.Text =
                $"Error al exportar: {ex.Message}";
        }
        finally
        {
            _exportando = false;

            ActualizarVistaResultados();
        }
    }
}