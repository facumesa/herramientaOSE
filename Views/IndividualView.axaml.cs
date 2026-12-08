using System;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using PinguiPro.Services;

namespace PinguiPro.Views;

public partial class IndividualView : UserControl
{
    private readonly EquipoService _equipoService = new();
    private readonly AccionesService _accionesService = new();

    private string _equipoActual = "";
    private bool _consultando = false;

    public IndividualView()
    {
        InitializeComponent();

        LimpiarResultado();

        Loaded += (_, _) => txtEquipo.Focus();
    }

    private void LimpiarResultado()
    {
        txtNombreEquipo.Text = "Sin consultar";
        txtIP.Text = "-";
        txtUsuario.Text = "-";
        txtDNS.Text = "-";
        txtOU.Text = "-";
        txtHora.Text = "-";

        txtBarraEstado.Text = "Listo para consultar";

        panelAcciones.IsEnabled = false;

        ActualizarEstado("Pendiente");
    }

    private async void BtnConsultar_Click(
        object? sender, RoutedEventArgs e)
    {
        await ConsultarAsync();
    }

    private async void TxtEquipo_KeyDown(
        object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            e.Handled = true;
            await ConsultarAsync();
        }
    }

    private async Task ConsultarAsync()
    {
        if (_consultando)
            return;

        string entrada = txtEquipo.Text?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(entrada))
        {
            txtBarraEstado.Text = "Ingresá un equipo";
            txtEquipo.Focus();
            return;
        }

        _consultando = true;
        _equipoActual = "";

        LimpiarResultado();

        btnConsultar.IsEnabled = false;
        txtEquipo.IsEnabled = false;

        btnConsultar.Content = "Consultando...";

        txtNombreEquipo.Text =
            _equipoService.NormalizarEquipo(entrada);

        txtBarraEstado.Text = "Consultando equipo...";

        ActualizarEstado("Consultando");

        try
        {
            var resultado =
                await _equipoService.ConsultarEquipoAsync(entrada);

            _equipoActual = resultado.Equipo;

            txtNombreEquipo.Text = resultado.Equipo;
            txtIP.Text = resultado.IP;
            txtUsuario.Text = resultado.Usuario;
            txtDNS.Text = resultado.DNS;
            txtOU.Text = resultado.OU;

            txtHora.Text =
                DateTime.Now.ToString("HH:mm:ss");

            ActualizarEstado(resultado.Estado);

            txtBarraEstado.Text = "Consulta finalizada";

            panelAcciones.IsEnabled =
                resultado.Estado == "En línea";
        }
        catch (Exception ex)
        {
            ActualizarEstado("Error");

            txtBarraEstado.Text =
                $"Error: {ex.Message}";
        }
        finally
        {
            _consultando = false;

            btnConsultar.IsEnabled = true;
            txtEquipo.IsEnabled = true;

            btnConsultar.Content = "Consultar";

            txtEquipo.Focus();
            txtEquipo.SelectAll();
        }
    }

    private void ActualizarEstado(string estado)
    {
        txtEstado.Text = estado;

        var (fondo, color) = estado switch
        {
            "En línea" =>
                ("#163B30", "#4ADE80"),

            "Sin conexión" =>
                ("#402326", "#F87171"),

            "No existe" =>
                ("#40351D", "#FBBF24"),

            "Consultando" =>
                ("#203654", "#60A5FA"),

            "Error" =>
                ("#402326", "#F87171"),

            "Sin DNS" =>
("#432D1C", "#FB923C"),

            _ =>
                ("#252E3D", "#94A3B8")
        };

        bdEstado.Background = Brush.Parse(fondo);
        elEstado.Fill = Brush.Parse(color);
        txtEstado.Foreground = Brush.Parse(color);
    }

    private void EjecutarAccion(Action<string> accion)
    {
        if (_consultando ||
            string.IsNullOrWhiteSpace(_equipoActual))
        {
            return;
        }

        try
        {
            accion(_equipoActual);
        }
        catch (Exception ex)
        {
            txtBarraEstado.Text = $"Error: {ex.Message}";
        }
    }

    public async Task ConsultarDesdeMultipleAsync(string equipo)
    {
        if (_consultando)
            return;

        txtEquipo.Text = equipo;

        await ConsultarAsync();
    }

    private void BtnRDP_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirRDP);
    }

    private void BtnCarpeta_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirCarpeta);
    }

    private void BtnPowerShell_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirPowerShell);
    }

    private void BtnQueryUser_Click(
        object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirQueryUser);
    }

    private void BtnPsExec_Click(
    object? sender, RoutedEventArgs e)
    {
        EjecutarAccion(_accionesService.AbrirPsExec);
    }
}