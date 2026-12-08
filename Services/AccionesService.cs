using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.IO;

namespace PinguiPro.Services;

public class AccionesService
{
    private void ValidarEquipo(string equipo)
    {
        if (string.IsNullOrWhiteSpace(equipo) ||
            !Regex.IsMatch(equipo, @"^[a-zA-Z0-9._-]+$"))
        {
            throw new ArgumentException(
                "El nombre del equipo no es válido.");
        }
    }

    public void AbrirRDP(string equipo)
    {
        ValidarEquipo(equipo);

        Process.Start(new ProcessStartInfo
        {
            FileName = "mstsc.exe",
            Arguments = $"/v:{equipo}",
            UseShellExecute = true
        });
    }

    public void AbrirCarpeta(string equipo)
    {
        ValidarEquipo(equipo);

        Process.Start(new ProcessStartInfo
        {
            FileName = "explorer.exe",
            Arguments = $@"\\{equipo}\C$",
            UseShellExecute = true
        });
    }

    public void AbrirCMD(string equipo)
    {
        ValidarEquipo(equipo);

        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/k ping -a {equipo}",
            UseShellExecute = true
        });
    }

    public void AbrirPowerShell(string equipo)
    {
        ValidarEquipo(equipo);

        Process.Start(new ProcessStartInfo
        {
            FileName = "powershell.exe",
            Arguments =
                $"-NoExit -NoProfile -Command " +
                $"\"Enter-PSSession -ComputerName '{equipo}'\"",
            UseShellExecute = true
        });
    }

    public void AbrirQueryUser(string equipo)
    {
        ValidarEquipo(equipo);

        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments = $"/k query user /server:{equipo}",
            UseShellExecute = true
        });
    }

    private string? BuscarPsExec()
    {
        string rutaConfigurada =
    SettingsService.Actual.RutaPsExec;

        if (!string.IsNullOrWhiteSpace(rutaConfigurada))
        {
            if (File.Exists(rutaConfigurada) &&
                string.Equals(
                    Path.GetFileName(rutaConfigurada),
                    "PsExec.exe",
                    StringComparison.OrdinalIgnoreCase))
            {
                return rutaConfigurada;
            }

            throw new FileNotFoundException(
                "La ruta de PsExec configurada no es válida.");
        }

        string rutaLocal = Path.Combine(
            AppContext.BaseDirectory,
            "PsExec.exe");

        if (File.Exists(rutaLocal))
            return rutaLocal;

        string? path =
            Environment.GetEnvironmentVariable("PATH");

        if (string.IsNullOrWhiteSpace(path))
            return null;

        foreach (string carpeta in path.Split(Path.PathSeparator))
        {
            if (string.IsNullOrWhiteSpace(carpeta))
                continue;

            string ruta = Path.Combine(
                carpeta.Trim().Trim('"'),
                "PsExec.exe");

            if (File.Exists(ruta))
                return ruta;
        }

        return null;
    }
    public void AbrirPsExec(string equipo)
    {
        ValidarEquipo(equipo);

        string? rutaPsExec = BuscarPsExec();

        if (rutaPsExec == null)
        {
            throw new FileNotFoundException(
                "No se encontró PsExec.exe.");
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = "cmd.exe",
            Arguments =
                $"/k \"\"{rutaPsExec}\" \\\\{equipo} cmd\"",
            UseShellExecute = true
        });
    }
}