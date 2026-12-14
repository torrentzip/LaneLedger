/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Represents a team in the league. A Team is composed of Bowlers, and
 * each Bowler is composed of Scores, so the team's totals come from the
 * scores of its bowlers. The bowler list is private and only changed
 * through AddBowler and RemoveBowler. Implements IReportable.
*/
using System.Text;

public class Team : IReportable
{
    private readonly List<Bowler> m_bowlers = new List<Bowler>();
    private string m_name = "";

    public int TeamId { get; set; }

    public string Name
    {
        get { return m_name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Team name cannot be blank.");
            }
            m_name = value.Trim();
        }
    }

    //Read-only view of the bowlers; changes go through AddBowler/RemoveBowler
    public IReadOnlyList<Bowler> Bowlers
    {
        get { return m_bowlers; }
    }

    public Team(int teamId, string name)
    {
        TeamId = teamId;
        Name = name;
    }

    public void AddBowler(Bowler bowler)
    {
        if (bowler == null)
        {
            throw new ArgumentNullException(nameof(bowler));
        }
        bowler.TeamId = TeamId;
        m_bowlers.Add(bowler);
    }

    public void RemoveBowler(int bowlerId)
    {
        m_bowlers.RemoveAll(b => b.BowlerId == bowlerId);
    }

    //Total pins for every score of every bowler on the team
    public int GetTotalPins()
    {
        return m_bowlers.Sum(b => b.Scores.Sum(s => s.Pins));
    }

    //Total pins divided by total games bowled, rounded down
    public int GetTeamAverage()
    {
        int games = m_bowlers.Sum(b => b.Scores.Count);
        if (games == 0)
        {
            return 0;
        }
        return GetTotalPins() / games;
    }

    public string GetReport()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("Team Report: " + Name);
        sb.AppendLine(string.Format("Bowlers: {0}   Team Average: {1}   Total Pins: {2}",
            m_bowlers.Count, GetTeamAverage(), GetTotalPins()));

        if (m_bowlers.Count == 0)
        {
            sb.AppendLine("  No bowlers on this team yet.");
        }
        else
        {
            sb.AppendLine(string.Format("  {0,-22}{1,-13}{2,5}{3,7}", "Name", "Type", "Avg", "Hdcp"));
            foreach (Bowler b in m_bowlers)
            {
                sb.AppendLine(string.Format("  {0,-22}{1,-13}{2,5}{3,7}",
                    b.Name, b.GetBowlerType(), b.CalculateAverage(), b.CalculateHandicap()));
            }
        }

        return sb.ToString().TrimEnd();
    }

    public override string ToString()
    {
        return string.Format("{0} | Bowlers: {1} | Total Pins: {2}",
            Name, m_bowlers.Count, GetTotalPins());
    }
}
