using System;
using System.IO;
using System.Text.Json;
using PinguiPro.Models;

namespace PinguiPro.Services;

public static class SettingsService
{
    private static readonly string CarpetaConfiguracion =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "PinguiPro");

    private static readonly string ArchivoConfiguracion =
        Path.Combine(
            CarpetaConfiguracion,
            "settings.json");

    public static AppSettings Actual { get; private set; } =
        new AppSettings();

    public static string? UltimoError { get; private set; }

    public static void Cargar()
    {
        UltimoError = null;

        try
        {
            if (!File.Exists(ArchivoConfiguracion))
            {
                Actual = new AppSettings();
                return;
            }

            string json = File.ReadAllText(
                ArchivoConfiguracion);

            Actual =
                JsonSerializer.Deserialize<AppSettings>(json)
                ?? new AppSettings();

            Validar(Actual);
        }
        catch (Exception ex)
        {
            Actual = new AppSettings();
            UltimoError = ex.Message;
        }
    }

    public static void Guardar(AppSettings configuracion)
    {
        Validar(configuracion);

        Directory.CreateDirectory(
            CarpetaConfiguracion);

        string json = JsonSerializer.Serialize(
            configuracion,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        File.WriteAllText(
            ArchivoConfiguracion,
            json);

        Actual = configuracion;
        UltimoError = null;
    }

    public static void Restaurar()
    {
        Guardar(new AppSettings());
    }

    private static void Validar(AppSettings configuracion)
    {
        configuracion.ConsultasSimultaneas =
            Math.Clamp(
                configuracion.ConsultasSimultaneas, 1, 10);

        configuracion.TimeoutPing =
            Math.Clamp(
                configuracion.TimeoutPing, 100, 10000);

        configuracion.TimeoutQueryUser =
            Math.Clamp(
                configuracion.TimeoutQueryUser, 1000, 30000);

        configuracion.RutaPsExec =
            configuracion.RutaPsExec?.Trim() ?? "";
    }
}