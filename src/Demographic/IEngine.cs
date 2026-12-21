namespace Demographic;

public interface IEngine
{
    int Year { get; }
    int EndYear { get; }
    SimulationResult Run(List<InitialAgeItem> initialAgeItems, long populationCount);
    event EventHandler<YearTickEventArgs> YearTick;
}
