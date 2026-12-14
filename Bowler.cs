/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Abstract base class for everyone in the league. It holds what all
 * bowlers have in common (name, starting average, team, and a list of
 * Scores) and does the average, high game, and high series math.
 * The handicap rule and the bowler type are abstract, so each child
 * class (RegularBowler, SubstituteBowler) supplies its own version.
 * This class cannot be instantiated.
 *
 * Access specifiers: the score list is private and only changed through
 * AddScore and RemoveScore; the constructor and BaseScore are protected
 * so only child classes can use them; everything else is public.
*/
using System.Text;

public abstract class Bowler : IReportable
{
    //League base score used in the handicap math
    protected const int BaseScore = 200;

    private readonly List<Score> m_scores = new List<Score>();
    private string m_name = "";
    private int m_startingAverage;

    public int BowlerId { get; set; }
    public int TeamId { get; set; }

    public string Name
    {
        get { return m_name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Name cannot be blank.");
            }
            m_name = value.Trim();
        }
    }

    public int StartingAverage
    {
        get { return m_startingAverage; }
        set
        {
            if (value < 0 || value > 300)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Starting average must be 0 to 300.");
            }
            m_startingAverage = value;
        }
    }

    //Read-only view of the scores; changes go through AddScore/RemoveScore
    public IReadOnlyList<Score> Scores
    {
        get { return m_scores; }
    }

    protected Bowler(int bowlerId, string name, int startingAverage, int teamId)
    {
        BowlerId = bowlerId;
        Name = name;
        StartingAverage = startingAverage;
        TeamId = teamId;
    }

    public void AddScore(Score score)
    {
        if (score == null)
        {
            throw new ArgumentNullException(nameof(score));
        }

        //A bowler can only have one score for each week and game number
        foreach (Score existing in m_scores)
        {
            if (existing.WeekNumber == score.WeekNumber && existing.GameNumber == score.GameNumber)
            {
                throw new InvalidOperationException(string.Format(
                    "{0} already has a score for week {1}, game {2}.",
                    Name, score.WeekNumber, score.GameNumber));
            }
        }

        m_scores.Add(score);
    }

    public void RemoveScore(int scoreId)
    {
        m_scores.RemoveAll(s => s.ScoreId == scoreId);
    }

    //Total pins divided by games bowled, rounded down.
    //Uses the starting average until the bowler has a score.
    public int CalculateAverage()
    {
        if (m_scores.Count == 0)
        {
            return m_startingAverage;
        }
        return m_scores.Sum(s => s.Pins) / m_scores.Count;
    }

    public int GetHighGame()
    {
        if (m_scores.Count == 0)
        {
            return 0;
        }
        return m_scores.Max(s => s.Pins);
    }

    //The highest total of one week's games
    public int GetHighSeries()
    {
        if (m_scores.Count == 0)
        {
            return 0;
        }
        return m_scores.GroupBy(s => s.WeekNumber).Max(g => g.Sum(s => s.Pins));
    }

    //Each child class supplies its own handicap rule and type name
    public abstract int CalculateHandicap();
    public abstract string GetBowlerType();

    public string GetReport()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Bowler Report: " + Name);
        sb.AppendLine("Type: " + GetBowlerType());
        sb.AppendLine("Average: " + CalculateAverage());
        sb.AppendLine("Handicap: " + CalculateHandicap());
        sb.AppendLine("High Game: " + GetHighGame());
        sb.AppendLine("High Series: " + GetHighSeries());
        sb.AppendLine("Scores by week:");

        if (m_scores.Count == 0)
        {
            sb.AppendLine("  No scores entered yet.");
        }
        else
        {
            foreach (IGrouping<int, Score> week in m_scores.GroupBy(s => s.WeekNumber).OrderBy(g => g.Key))
            {
                string games = string.Join(", ", week.OrderBy(s => s.GameNumber).Select(s => s.Pins));
                sb.AppendLine(string.Format("  Week {0}: {1} (series {2})",
                    week.Key, games, week.Sum(s => s.Pins)));
            }
        }

        return sb.ToString().TrimEnd();
    }

    public override string ToString()
    {
        return string.Format("{0} | {1} | Avg: {2} | Handicap: {3}",
            Name, GetBowlerType(), CalculateAverage(), CalculateHandicap());
    }
}
