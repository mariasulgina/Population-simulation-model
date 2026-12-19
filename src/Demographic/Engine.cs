namespace Demographic;

public class Engine : IEngine
{
    private List<Person>? PersonCollection { get; set; }
    private List<Person>? NewbornsThisYear { get; set; }
    private double BirthRateFactor { get; set; }
    private const double PeoplePerPerson = 100_000.0;
    private const int ScaleFactor = 1;
    public int Year { get; private set; }
    public int EndYear { get; }
    public List<DeathRulesItem> DeathRulesItems { get; }
    public event EventHandler<YearTickEventArgs>? YearTick;

    public Engine(int year, int endYear, List<DeathRulesItem> deathRulesItems)
    {
        Year = year;
        EndYear = endYear;
        DeathRulesItems = deathRulesItems;
    }

    public SimulationResult Run(List<InitialAgeItem> initialAgeItems, long populationCount)
    {
        PersonCollection = CreatePopulationFromInitialAge(initialAgeItems, populationCount);
        NewbornsThisYear = new List<Person>();
        var simulationResult = new SimulationResult();

        var alivePersons = new List<Person>(PersonCollection.Where(p => p.IsAlive));

        for (int currentYear = Year; currentYear <= EndYear; currentYear++)
        {
            Year = currentYear;

            int adultMen = alivePersons.Count(p => p.Gender == Gender.Men && p.Age >= 18 && p.Age <= 45);
            int adultWomen = alivePersons.Count(p => p.Gender == Gender.Women && p.Age >= 18 && p.Age <= 45);
            BirthRateFactor = adultWomen == 0 ? 0 : Math.Min(1.0, adultMen / (double)adultWomen);

            YearTick?.Invoke(this, new YearTickEventArgs(Year)); //вдруг никто не подписан 

            if (NewbornsThisYear.Count > 0)
            {
                PersonCollection.AddRange(NewbornsThisYear);
                alivePersons.AddRange(NewbornsThisYear.Where(p => p.IsAlive));
                NewbornsThisYear.Clear();
            }

            alivePersons.RemoveAll(p => !p.IsAlive);

            long maleCount = 0;
            long femaleCount = 0;
            foreach (var person in alivePersons)
            {
                if (person.Gender == Gender.Men)
                    maleCount++;
                else
                    femaleCount++;
            }

            simulationResult.TotalPopulationByYear.Add(new YearPopulationPoint(Year, alivePersons.Count * ScaleFactor, maleCount * ScaleFactor, femaleCount * ScaleFactor));
        }

        var aliveMales = alivePersons.Where(p => p.Gender == Gender.Men).ToList();
        var aliveFemales = alivePersons.Where(p => p.Gender == Gender.Women).ToList();

        simulationResult.AgeGroupMale = new AgeGroupsFinal(aliveMales.Count(p => p.Age <= 18) * ScaleFactor,  // simulationResult.AgeGroupMale = new AgeGroupsFinal(PersonCollection.Count(p => p.IsAlive && p.Gender == Gender.Men && p.Age <= 18),
        aliveMales.Count(p => p.Age >= 19 && p.Age <= 45) * ScaleFactor,
        aliveMales.Count(p => p.Age >= 45 && p.Age <= 65) * ScaleFactor,
        aliveMales.Count(p => p.Age >= 65 && p.Age <= 100) * ScaleFactor);
        simulationResult.AgeGroupFemale = new AgeGroupsFinal(aliveFemales.Count(p => p.Age <= 18) * ScaleFactor,
        aliveFemales.Count(p => p.Age >= 19 && p.Age <= 45) * ScaleFactor,
        aliveFemales.Count(p => p.Age >= 45 && p.Age <= 65) * ScaleFactor,
        aliveFemales.Count(p => p.Age >= 65 && p.Age <= 100) * ScaleFactor);

        return simulationResult;
    }

    private List<Person> CreatePopulationFromInitialAge(List<InitialAgeItem> initialAgeData, long populationCount)
    {
        var people = new List<Person>();
        double probabilityHavingGirl = 0.5;

        foreach (var initialAgeItem in initialAgeData)
        {
            int count = (int)Math.Round(populationCount * initialAgeItem.SharePer1000People / PeoplePerPerson);
            for (int j = 0; j < count; j++)
            {
                int age = initialAgeItem.Age;
                bool happend = ProbabilityCalculator.IsEventHappened(probabilityHavingGirl);
                Gender gender = happend ? Gender.Women : Gender.Men;
                var person = new Person(gender, Year - age, this);

                this.YearTick += person.OnYearTick;
                person.ChildBirth += this.OnChildBirth;

                people.Add(person);
            }
        }

        return people;
    }

    private void OnChildBirth(object? sender, ChildBirthEventArgs e)
    {
        if (BirthRateFactor == 0 || !ProbabilityCalculator.IsEventHappened(BirthRateFactor))
            return;

        var child = new Person(e.Gender, e.Year, this);
        NewbornsThisYear!.Add(child);

        this.YearTick += child.OnYearTick;
        child.ChildBirth += this.OnChildBirth;
    }
}
