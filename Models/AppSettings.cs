namespace PinguiPro.Models;

public class AppSettings
{
    public int ConsultasSimultaneas { get; set; } = 5;

    public int TimeoutPing { get; set; } = 1000;

    public int TimeoutQueryUser { get; set; } = 5000;

    public bool ReintentarDNS { get; set; } = true;

    public string RutaPsExec { get; set; } = "";
}