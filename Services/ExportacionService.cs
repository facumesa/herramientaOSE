using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using PinguiPro.Models;

namespace PinguiPro.Services;

public class ExportacionService
{
    public async Task ExportarCsvAsync(
        Stream archivo,
        IEnumerable<EquipoResultado> resultados)
    {
        using var writer = new StreamWriter(
            archivo,
            new UTF8Encoding(true),
            1024,
            leaveOpen: true);

        await writer.WriteLineAsync(
            "Equipo;Estado;IP;Usuario;OU;DNS");

        foreach (var resultado in resultados)
        {
            string linea = string.Join(";",
                EscaparCampo(resultado.Equipo),
                EscaparCampo(resultado.Estado),
                EscaparCampo(resultado.IP),
                EscaparCampo(resultado.Usuario),
                EscaparCampo(resultado.OU),
                EscaparCampo(resultado.DNS));

            await writer.WriteLineAsync(linea);
        }

        await writer.FlushAsync();
    }

    private string EscaparCampo(string? valor)
    {
        valor ??= "";

        string limpio = valor.TrimStart();

        // Prevenir la interpretación de fórmulas en Excel.
        if (limpio.StartsWith("=") ||
            limpio.StartsWith("+") ||
            limpio.StartsWith("-") ||
            limpio.StartsWith("@"))
        {
            valor = "'" + valor;
        }

        return "\"" + valor.Replace("\"", "\"\"") + "\"";
    }
}