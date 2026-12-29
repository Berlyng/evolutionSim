using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using EvolutionSim.Desktop.Pages;
using EvolutionSim.Simulation;

namespace EvolutionSim.Desktop;

public partial class MainWindow : Window
{
    private readonly SimulationController controller = SimulationFactory.CreateControllerDefault();
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(150) };
    private readonly DashboardPage dashboard;

    public MainWindow()
    {
        InitializeComponent();
        dashboard = new DashboardPage();
        timer.Tick += (_, _) =>
        {
            controller.Tick();
            Refresh();
        };
        Closed += (_, _) => timer.Stop();
        ShowPage(dashboard, DashboardNavButton);
        Refresh();
    }

    private void Refresh()
    {
        if (!controller.IsRunning) timer.Stop();
        var state = controller.State.AsReadOnly();
        var last = controller.LastResult;
        StatusText.Text = controller.IsCompleted ? "Finalizada" : controller.IsRunning ? "En marcha" : "Pausada";
        StartButton.IsEnabled = StepButton.IsEnabled = controller.CanStep && !controller.IsRunning;
        PauseButton.IsEnabled = controller.IsRunning;
        dashboard.CycleText.Text = state.CurrentCycle.ToString();
        dashboard.PopulationText.Text = state.Population.Count.ToString();
        dashboard.SpeciesText.Text = state.DetectedSpecies.Count.ToString();
        dashboard.BirthsText.Text = (last?.Births ?? 0).ToString();
        dashboard.DeathsText.Text = (last?.Deaths ?? 0).ToString();
        dashboard.GenerationText.Text = (last?.AverageGeneration ?? 0).ToString("F2");
        dashboard.DataContext = new
        {
            RegionRows = last?.Regions.Select(r => new
            {
                r.Name, r.Temperature, r.Population, r.Births, r.Deaths, r.PlantBiomass,
                OptimalTemperature = r.AverageOptimalTemperature, ThermalTolerance = r.AverageThermalTolerance,
                Size = r.AverageSize, Metabolism = r.AverageMetabolism
            }),
            SpeciesRows = state.DetectedSpecies.Select(s => new
            {
                SpeciesLabel = $"S{s.SpeciesId}", s.Population, s.FirstDetectedCycle,
                OptimalTemperature = s.AverageOptimalTemperature, ThermalTolerance = s.AverageThermalTolerance,
                Size = s.AverageSize, Metabolism = s.AverageMetabolism
            })
        };
    }

    private void ShowPage(Page page, Button button)
    {
        MainFrame.Content = page;
        PageTitleText.Text = button.Content.ToString();
        PageSubtitleText.Text = page == dashboard ? "Estado de la simulación" : "Vista sin conexión a datos";
    }

    private void StartButton_Click(object sender, RoutedEventArgs e)
    {
        controller.Start();
        timer.Start();
        Refresh();
    }

    private void PauseButton_Click(object sender, RoutedEventArgs e)
    {
        controller.Pause();
        Refresh();
    }

    private void StepButton_Click(object sender, RoutedEventArgs e)
    {
        controller.Step();
        Refresh();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        controller.Reset();
        Refresh();
    }

    private void SpeedComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (((ComboBox)sender).SelectedItem is ComboBoxItem { Tag: string tag } && int.TryParse(tag, out int ms))
            timer.Interval = TimeSpan.FromMilliseconds(ms);
    }

    private void DashboardNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(dashboard, (Button)sender);
    private void SpeciesHistoryNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new SpeciesHistoryPage(), (Button)sender);
    private void PhylogenyNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new PhylogenyPage(), (Button)sender);
    private void GeneticsNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new GeneticsPage(), (Button)sender);
    private void TrendsNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new TrendsPage(), (Button)sender);
    private void PatchesNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new PatchesPage(), (Button)sender);
    private void MovementNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new MovementPage(), (Button)sender);
    private void ReplayNavButton_Click(object sender, RoutedEventArgs e) =>
        ShowPage(new ReplayPage(), (Button)sender);
}
