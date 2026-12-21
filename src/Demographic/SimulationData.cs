namespace Demographic;

public record InitialAgeItem(int Age, double SharePer1000People);

public record DeathRulesItem(int PrimaryAge, int FinalAge, double ProbabilityMaleDeath, double ProbabilityFemaleDeath);
