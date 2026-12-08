using Avalonia.Media;

namespace PinguiPro.Models;

public class EquipoResultado
{
    public string Equipo { get; set; } = "";
    public string Estado { get; set; } = "";
    public string IP { get; set; } = "";
    public string Usuario { get; set; } = "";
    public string OU { get; set; } = "";
    public string DNS { get; set; } = "";

    public IBrush ColorEstado => Estado switch
    {
        "En línea" => Brush.Parse("#4ADE80"),
        "Sin conexión" => Brush.Parse("#F87171"),
        "No existe" => Brush.Parse("#FBBF24"),
        "Sin DNS" => Brush.Parse("#FB923C"),
        _ => Brush.Parse("#94A3B8")
    };
}