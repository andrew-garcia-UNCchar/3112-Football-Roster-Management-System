namespace ITCS_3112_Project.Domain;

public class CoachAvailability
{
    public DateTime Start { get;  }
    public DateTime End { get;  }

    public CoachAvailability(DateTime start, DateTime end)
    {
        if (start.Kind == DateTimeKind.Utc)
        {
            start = start.ToLocalTime();
        }

        if (end.Kind == DateTimeKind.Utc)
        {
            end = end.ToLocalTime();
        }

        if (end <= start)
        {
            throw new ArgumentOutOfRangeException("Availability must end after it starts.");
        }
        
        Start = start;
        End = end;
    }

    public bool Contains(DateTime time)
    {
        if (time.Kind == DateTimeKind.Utc)
        {
            time = time.ToLocalTime();
        }

        return time >= Start && time < End;
    }

    public bool Overlaps(CoachAvailability other)
    {
        return Start < other.End && End > other.Start;
    }
}