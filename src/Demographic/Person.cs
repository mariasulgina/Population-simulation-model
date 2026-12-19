namespace Demographic;

public enum Gender
{
    Women,
    Men
}

public class Person
{
    public Gender Gender { get; }
    public int YearOfBirth { get; }
    public bool IsAlive { get; set; } = true;
    public int? YearOfDeath { get; set; }
    public Engine Engine { get; }
    public int Age
    {
        get
        {
            return Engine.Year - YearOfBirth;
        }
    }

    public Person(Gender gender, int yearOfBirth, Engine engine)
    {
        Gender = gender;
        YearOfBirth = yearOfBirth;
        Engine = engine;
    }
    public event EventHandler<ChildBirthEventArgs>? ChildBirth;

    public void OnYearTick(object? sender, YearTickEventArgs e)
    {
        if (IsAlive) {
            foreach (var deathRulesItem in Engine.DeathRulesItems)
            {
                if (Age >= deathRulesItem.PrimaryAge && Age <= deathRulesItem.FinalAge)
                {
                    double probabilityHavingDeath = Gender == Gender.Women ? deathRulesItem.ProbabilityFemaleDeath : deathRulesItem.ProbabilityMaleDeath;
                    bool happendDeath = ProbabilityCalculator.IsEventHappened(probabilityHavingDeath);
                    if (happendDeath) 
                    {
                        IsAlive = false;
                        YearOfDeath = e.Year;
                    }
                    break;
                }
            }

            if (Gender == Gender.Women && Age >= 18 && Age <= 45)
            {
                double probabilityСhildbirth = 0.151;
                bool happendСhildbirth = ProbabilityCalculator.IsEventHappened(probabilityСhildbirth);
                if (happendСhildbirth)
                {
                    double probabilityHavingGirl = 0.55;
                    bool happendGender = ProbabilityCalculator.IsEventHappened(probabilityHavingGirl);
                    Gender gender = happendGender ? Gender.Women : Gender.Men;
                    ChildBirth?.Invoke(this, new ChildBirthEventArgs(e.Year, gender));
                }
            }
        }
    }
}
