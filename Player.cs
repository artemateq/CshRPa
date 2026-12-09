using System;

internal class Player
{
    public const int PointsPerLevel = 100;

    private int score;

    public Player(string name)
    {
        Name = name;
        Level = 1;
    }

    public string Name { get; set; }

    public int Level { get; private set; }

    public int Score
    {
        get { return score; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Очки не можуть бути від'ємними.");

            score = value;
            int reached = score / PointsPerLevel + 1;
            if (reached > Level)
                Level = reached;
        }
    }

    public override string ToString()
    {
        return $"{Name}: очки {Score}, рівень {Level}";
    }
}
