using System.ComponentModel;
using CsvHelper;
using System.Globalization;

namespace Demographic.FileOperations;

public class DeathRulesReader : IFileReader<List<TableRowDeathRules>>
{
    public List<TableRowDeathRules> ReadFile(string filePath)
    {
        using StreamReader sr = new StreamReader(filePath);
        using CsvReader csvSr = new CsvReader(sr, CultureInfo.InvariantCulture);

        var csvTable = csvSr.GetRecords<TableRowDeathRules>();
        return new List<TableRowDeathRules>(csvTable);
    }
}
