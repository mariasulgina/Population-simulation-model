namespace Demographic;

public class SimulationResult
{
    public List<YearPopulationPoint> TotalPopulationByYear { get; } = new();                                                    //1 раз создаем, чтобы не меенять сам List, а списак наполняем методом Add
    public AgeGroupsFinal? AgeGroupMale { get; set; }                                                                           //тут ничего не создаем, а под конец моделирования заполняем наши поля
    public AgeGroupsFinal? AgeGroupFemale { get; set; }
}

public record AgeGroupsFinal(long Age0_18, long Age19_45, long Age45_65, long Age65_100);

public record YearPopulationPoint(int Year, long Total, long Male, long Female);
