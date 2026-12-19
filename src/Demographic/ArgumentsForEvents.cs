namespace Demographic;

public class ChildBirthEventArgs : EventArgs
{
    public int Year { get; set; }
    public Gender Gender { get; set; }

    public ChildBirthEventArgs(int year, Gender gender)
    {
        Year = year;
        Gender = gender;
    }
}

public class YearTickEventArgs : EventArgs
{
    public int Year { get; set; }

    public YearTickEventArgs(int year)
    {
        Year = year;
    }
}
