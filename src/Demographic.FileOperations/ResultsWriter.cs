using System.Text;

namespace Demographic.FileOperations;
using Demographic;

public class ResultsWriter : IFileWriter<SimulationResult>
{
    public void WriteAllFiles(SimulationResult simulationResult, string outputFolder)
    {
        Directory.CreateDirectory(outputFolder);

        WriteTotalPopulationByYear(simulationResult, outputFolder);
        WriteMalePopulationByYear(simulationResult, outputFolder);
        WriteFemalePopulationByYear(simulationResult, outputFolder);
        WriteMaleAgeGroupsFinal(simulationResult, outputFolder);
        WriteFemaleAgeGroupsFinal(simulationResult, outputFolder);
    }

    public void WriteTotalPopulationByYear(SimulationResult simulationResult, string outputFolder)
    {
        var path = Path.Combine(outputFolder, "population_total.csv");

        using var writer = new StreamWriter(path);
        writer.WriteLine("Year,Total");

        foreach (var item in simulationResult.TotalPopulationByYear)
        {
            writer.WriteLine($"{item.Year},{item.Total}");
        }
    }

    public void WriteMalePopulationByYear(SimulationResult simulationResult, string outputFolder)
    {
        var path = Path.Combine(outputFolder, "population_male.csv");

        using var writer = new StreamWriter(path);
        writer.WriteLine("Year,Male");

        foreach (var item in simulationResult.TotalPopulationByYear)
        {
            writer.WriteLine($"{item.Year},{item.Male}");
        }
    }

    public void WriteFemalePopulationByYear(SimulationResult simulationResult, string outputFolder)
    {
        var path = Path.Combine(outputFolder, "population_female.csv");

        using var writer = new StreamWriter(path);
        writer.WriteLine("Year,Female");

        foreach (var item in simulationResult.TotalPopulationByYear)
        {
            writer.WriteLine($"{item.Year},{item.Female}");
        }
    }

    public void WriteMaleAgeGroupsFinal(SimulationResult simulationResult, string outputFolder)
    {
        var path = Path.Combine(outputFolder, "age_groups_male_final.csv");

        using var writer = new StreamWriter(path);
        writer.WriteLine("Age0_18,Age19_45,Age45_65,Age65_100");

        var item = simulationResult.AgeGroupMale ?? throw new InvalidOperationException("AgeGroupMale null");
        writer.WriteLine($"{item.Age0_18},{item.Age19_45},{item.Age45_65},{item.Age65_100}");
    }

    public void WriteFemaleAgeGroupsFinal(SimulationResult simulationResult, string outputFolder)
    {
        var path = Path.Combine(outputFolder, "age_groups_female_final.csv");

        using var writer = new StreamWriter(path);
        writer.WriteLine("Age0_18,Age19_45,Age45_65,Age65_100");

        var item = simulationResult.AgeGroupFemale ?? throw new InvalidOperationException("AgeGroupFemale null");
        writer.WriteLine($"{item.Age0_18},{item.Age19_45},{item.Age45_65},{item.Age65_100}");
    }
}
