using System.ComponentModel;
using CsvHelper;
using System.Globalization;

namespace Demographic.FileOperations;

public class InitialAgeReader : IFileReader<List<TableRowInitialAge>>
{
    public List<TableRowInitialAge> ReadFile(string filePath)
    {
        using StreamReader sr = new StreamReader(filePath);
        using CsvReader csvSr = new CsvReader(sr, CultureInfo.InvariantCulture);

        var csvTable = csvSr.GetRecords<TableRowInitialAge>();
        return new List<TableRowInitialAge>(csvTable);
    }
}
