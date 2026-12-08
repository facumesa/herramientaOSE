using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using PinguiPro.Models;
using PinguiPro.Services;

namespace PinguiPro.Views;

public partial class SettingsView : UserControl
{
    public SettingsView()
    {
        InitializeComponent();

        CargarValores();
    }

    private void CargarValores()
    {
        MostrarValores(SettingsService.Actual);

        if (!string.IsNullOrWhiteSpace(SettingsService.UltimoError))
        {
            MostrarEstado(
                "No se pudo cargar la configuración guardada.",
                "#FBBF24");
        }
    }

    private void MostrarValores(AppSettings configuracion)
    {
        numConsultas.Value =
            configuracion.ConsultasSimultaneas;

        numTimeoutPing.Value =
            configuracion.TimeoutPing;

        numTimeoutQueryUser.Value =
            configuracion.TimeoutQueryUser;

        swReintentarDNS.IsChecked =
            configuracion.ReintentarDNS;

        txtRutaPsExec.Text =
            configuracion.RutaPsExec;
    }

    private void BtnGuardar_Click(
        object? sender, RoutedEventArgs e)
    {
        try
        {
            var configuracion = new AppSettings
            {
                ConsultasSimultaneas =
                    (int)(numConsultas.Value ?? 5),

                TimeoutPing =
                    (int)(numTimeoutPing.Value ?? 1000),

                TimeoutQueryUser =
                    (int)(numTimeoutQueryUser.Value ?? 5000),

                ReintentarDNS =
                    swReintentarDNS.IsChecked == true,

                RutaPsExec =
                    txtRutaPsExec.Text?.Trim() ?? ""
            };

            SettingsService.Guardar(configuracion);

            CargarValores();

            MostrarEstado(
                "Configuración guardada correctamente.",
                "#4ADE80");
        }
        catch (Exception ex)
        {
            MostrarEstado(
                $"Error: {ex.Message}",
                "#F87171");
        }
    }

    private void BtnRestaurar_Click(
        object? sender, RoutedEventArgs e)
    {
        MostrarValores(new AppSettings());

        MostrarEstado(
            "Valores restaurados. Guardá para aplicar los cambios.",
            "#FBBF24");
    }

    private void MostrarEstado(
        string mensaje, string color)
    {
        txtEstadoConfiguracion.Text = mensaje;

        txtEstadoConfiguracion.Foreground =
            Brush.Parse(color);
    }
}