using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using PinguiPro.Models;
using System.Diagnostics;
using System.Linq;
using System.DirectoryServices;

namespace PinguiPro.Services;

public class EquipoService
{
    public string NormalizarEquipo(string entrada)
    {
        entrada = entrada.Trim();

        if (Regex.IsMatch(entrada, @"^[0-9]{5}$"))
        {
            return "PC" + entrada;
        }

        return entrada.ToUpperInvariant();
    }

    public bool EsDireccionIP(string entrada)
    {
        return Regex.IsMatch(
            entrada,
            @"^(?:\d{1,3}\.){3}\d{1,3}$")
            && IPAddress.TryParse(entrada, out _);
    }

    public async Task<EquipoResultado> ConsultarEquipoAsync(
        string entrada)
    {
        string equipo = NormalizarEquipo(entrada);

        var resultado = new EquipoResultado
        {
            Equipo = equipo,
            Estado = "Sin conexión",
            IP = "-",
            Usuario = "-",
            OU = "-",
            DNS = "-"
        };

        if (string.IsNullOrWhiteSpace(equipo) ||
            !Regex.IsMatch(equipo, @"^[a-zA-Z0-9._-]+$"))
        {
            resultado.Estado = "Entrada inválida";
            return resultado;
        }

        IPAddress? direccionIP = null;

        // RESOLUCIÓN DNS

        if (EsDireccionIP(equipo))
        {
            direccionIP = IPAddress.Parse(equipo);

            resultado.IP = direccionIP.ToString();

            try
            {
                var host = await Dns.GetHostEntryAsync(direccionIP);

                resultado.Equipo = host.HostName
                    .Split('.')[0]
                    .ToUpperInvariant();

                resultado.DNS = "Resuelto";
            }
            catch
            {
                resultado.DNS = "No resuelto";

                resultado.OU =
                    await ObtenerOUAsync(resultado.Equipo);

                resultado.Estado =
                    resultado.OU == "No encontrada"
                        ? "No existe"
                        : "Sin DNS";

                return resultado;
            }
        }
        else
        {
            try
            {
                var direcciones =
                        await ResolverDnsAsync(equipo);

                foreach (var direccion in direcciones)
                {
                    if (direccion.AddressFamily ==
                        System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        direccionIP = direccion;
                        break;
                    }
                }

                if (direccionIP == null)
                {
                    resultado.Estado = "Sin IPv4";
                    resultado.DNS = "Sin IPv4";

                    return resultado;
                }

                resultado.IP = direccionIP.ToString();
                resultado.DNS = "Resuelto";
            }
            catch
            {
                resultado.Estado = "No existe";
                resultado.DNS = "No resuelto";

                resultado.OU =
                    await ObtenerOUAsync(resultado.Equipo);

                return resultado;
            }
        }

        // CONSULTA PING

        try
        {
            using var ping = new Ping();

            var respuesta = await ping.SendPingAsync(
                direccionIP,
                SettingsService.Actual.TimeoutPing);

            resultado.Estado =
                respuesta.Status == IPStatus.Success
                    ? "En línea"
                    : "Sin conexión";
        }
        catch
        {
            resultado.Estado = "Sin conexión";
        }

        // CONSULTA DE USUARIOS

        if (resultado.Estado == "En línea")
        {
            resultado.Usuario =
                await ObtenerUsuarioAsync(resultado.Equipo);
        }

        // CONSULTA DE ACTIVE DIRECTORY

        resultado.OU =
            await ObtenerOUAsync(resultado.Equipo);

        return resultado;
    }

    private async Task<string> ObtenerUsuarioAsync(string equipo)
    {
        try
        {
            var configuracion = new ProcessStartInfo
            {
                FileName = "query.exe",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            configuracion.ArgumentList.Add("user");
            configuracion.ArgumentList.Add($"/server:{equipo}");

            using var proceso = new Process
            {
                StartInfo = configuracion
            };

            proceso.Start();

            var tareaSalida =
                proceso.StandardOutput.ReadToEndAsync();

            var tareaError =
                proceso.StandardError.ReadToEndAsync();

            var tareaProceso = proceso.WaitForExitAsync();

            if (await Task.WhenAny(
                    tareaProceso,
                    Task.Delay(SettingsService.Actual.TimeoutQueryUser)) != tareaProceso)
            {
                proceso.Kill(true);
                return "Tiempo de espera agotado";
            }

            await tareaProceso;

            string salida = await tareaSalida;
            string error = await tareaError;

            var lineas = salida.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);

            // Buscar el encabezado de Query User
            int encabezado = Array.FindIndex(lineas, linea =>
                linea.Contains("NOMBRE USUARIO",
                    StringComparison.OrdinalIgnoreCase) ||
                linea.Contains("USERNAME",
                    StringComparison.OrdinalIgnoreCase));

            if (encabezado >= 0)
            {
                var usuarios = lineas
                    .Skip(encabezado + 1)
                    .Select(linea => linea.Trim()
                        .TrimStart('>').Trim())
                    .Where(linea => Regex.IsMatch(
                        linea,
                        @"^\S+\s+.*\s\d+\s+\S+"))
                    .Select(linea => Regex.Split(linea, @"\s+")[0])
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToArray();

                if (usuarios.Length > 0)
                {
                    return string.Join(", ", usuarios);
                }
            }

            string mensaje = salida + error;

            if (mensaje.Contains("No User exists",
                    StringComparison.OrdinalIgnoreCase) ||
                mensaje.Contains("No existe ningún usuario",
                    StringComparison.OrdinalIgnoreCase) ||
                mensaje.Contains("No existe un usuario",
                    StringComparison.OrdinalIgnoreCase) ||
                mensaje.Contains("No hay usuarios",
                    StringComparison.OrdinalIgnoreCase))
            {
                return "Sin usuario";
            }

            return "No disponible";
        }
        catch (Exception ex)
        {
            return ex.Message;
        }
    }

    private async Task<string> ObtenerOUAsync(string equipo)
    {
        if (!OperatingSystem.IsWindows())
            return "No disponible";

        if (EsDireccionIP(equipo))
            return "No disponible";

        if (!Regex.IsMatch(equipo, @"^[a-zA-Z0-9._-]+$"))
            return "Entrada inválida";

        return await Task.Run(() =>
        {
            try
            {
                string nombreEquipo = equipo.Split('.')[0];

                using var buscador = new DirectorySearcher();

                buscador.Filter =
                    $"(&(objectCategory=computer)(sAMAccountName={nombreEquipo}$))";

                buscador.PropertiesToLoad.Add("distinguishedName");

                buscador.ClientTimeout = TimeSpan.FromSeconds(5);
                buscador.ServerTimeLimit = TimeSpan.FromSeconds(5);

                SearchResult? resultado = buscador.FindOne();

                if (resultado == null)
                    return "No encontrada";

                string dn =
                    resultado.Properties["distinguishedName"][0]
                    ?.ToString() ?? "";

                var ous = Regex.Split(dn, @"(?<!\\),")
                    .Where(p => p.StartsWith(
                        "OU=", StringComparison.OrdinalIgnoreCase))
                    .Select(p => p.Substring(3))
                    .ToList();

                if (ous.Count == 0)
                    return "Sin OU";

                return string.Join(" / ", ous);
            }
            catch
            {
                return "No disponible";
            }
        });
    }

    private async Task<IPAddress[]> ResolverDnsAsync(
    string equipo)
    {
        try
        {
            return await Dns.GetHostAddressesAsync(equipo);
        }
        catch (System.Net.Sockets.SocketException)
            when (SettingsService.Actual.ReintentarDNS)
        {
            await Task.Delay(500);

            return await Dns.GetHostAddressesAsync(equipo);
        }
    }
}