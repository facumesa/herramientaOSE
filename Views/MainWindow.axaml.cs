using Avalonia.Controls;
using Avalonia.Interactivity;
using PinguiPro.Services;

namespace PinguiPro.Views;

public partial class MainWindow : Window
{
    private readonly IndividualView _individualView;
    private readonly MultipleView _multipleView;
    private readonly SettingsView _settingsView;

    public MainWindow()
    {
        InitializeComponent();
        SettingsService.Cargar();

        _individualView = new IndividualView();
        _multipleView = new MultipleView();
        _settingsView = new SettingsView();
        _multipleView.SolicitarConsultaIndividual += async equipo =>
    {
    BtnIndividual_Click(
        this,
        new RoutedEventArgs());

    await _individualView.ConsultarDesdeMultipleAsync(equipo);
    };

        MainContent.Content = _individualView;
    }

    private void BtnIndividual_Click(
        object? sender, RoutedEventArgs e)
    {
        MainContent.Content = _individualView;

        btnIndividual.Classes.Add("active");
        btnMultiple.Classes.Remove("active");
        btnConfiguracion.Classes.Remove("active");
    }

    private void BtnMultiple_Click(
        object? sender, RoutedEventArgs e)
    {
        MainContent.Content = _multipleView;

        btnMultiple.Classes.Add("active");
        btnIndividual.Classes.Remove("active");
        btnConfiguracion.Classes.Remove("active");
    }

    private void BtnConfiguracion_Click(
    object? sender, RoutedEventArgs e)
{
    MainContent.Content = _settingsView;

    btnIndividual.Classes.Remove("active");
    btnMultiple.Classes.Remove("active");
    btnConfiguracion.Classes.Add("active");
}
}