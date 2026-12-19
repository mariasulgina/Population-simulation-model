// See https://aka.ms/new-console-template for more information

using System.Runtime.CompilerServices;
using Demographic;
using Demographic.FileOperations;
using System.CommandLine;

static class Program
{
    static void Main(string[] args)
    {
        var cfg = ParseArgs(args);

        List<TableRowInitialAge> initialAgeItems = new InitialAgeReader().ReadFile(cfg.InitialAgePath);
        List<TableRowDeathRules> deathRulesItems = new DeathRulesReader().ReadFile(cfg.DeathRulesPath);

        List<InitialAgeItem> initialAgeItemsForEngine = InitialAgeItemsForEngine(initialAgeItems);
        List<DeathRulesItem> deathRulesItemsForEngine = DeathRulesItemsForEngine(deathRulesItems);

        Engine engine = new Engine(cfg.StartYear, cfg.EndYear, deathRulesItemsForEngine);

        var simulationResult = engine.Run(initialAgeItemsForEngine, cfg.Population);
        IFileWriter<SimulationResult> writer = new ResultsWriter();
        SaveResults(simulationResult, cfg.OutputDir, writer);
    }

    static List<InitialAgeItem> InitialAgeItemsForEngine(List<TableRowInitialAge> rows)
    {
        return rows.Select(r => new InitialAgeItem(r.Age, r.SharePer1000People)).ToList();
    }

    static List<DeathRulesItem> DeathRulesItemsForEngine(List<TableRowDeathRules> rows)
    {
        return rows.Select(r => new DeathRulesItem(r.PrimaryAge, r.FinalAge, r.ProbabilityMaleDeath, r.ProbabilityFemaleDeath)).ToList();
    }

    static AppConfig ParseArgs(string[] args)
    {
        var dict = new Dictionary<string, string>();

        for (int i = 0; i < args.Length; i += 2)
            dict[args[i]] = args[i + 1];

        return new AppConfig
        {
            InitialAgePath = dict["--initialAge"],
            DeathRulesPath = dict["--deathRules"],
            StartYear = int.Parse(dict["--startYear"]),
            EndYear = int.Parse(dict["--endYear"]),
            Population = long.Parse(dict["--population"]),
            OutputDir = dict["--output"]
        };
    }

    static void SaveResults(SimulationResult result, string outputDir, IFileWriter<SimulationResult> writer)
    {
        writer.WriteAllFiles(result, outputDir);
    }
}

class AppConfig
{
    public string InitialAgePath { get; set; } = "";
    public string DeathRulesPath { get; set; } = "";
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public long Population { get; set; }
    public string OutputDir { get; set; } = "";
}
