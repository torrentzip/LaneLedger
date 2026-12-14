/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * The top level object that holds all of the teams. League has Teams,
 * Teams have Bowlers, and Bowlers have Scores, so the whole object tree
 * is built with composition. The team list is private and only changed
 * through AddTeam and RemoveTeam. Implements IReportable to print the
 * league standings.
*/
using System.Text;

public class League : IReportable
{
    private readonly List<Team> m_teams = new List<Team>();
    private string m_name = "";

    public string Name
    {
        get { return m_name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("League name cannot be blank.");
            }
            m_name = value.Trim();
        }
    }

    //Read-only view of the teams; changes go through AddTeam/RemoveTeam
    public IReadOnlyList<Team> Teams
    {
        get { return m_teams; }
    }

    public League(string name)
    {
        Name = name;
    }

    public void AddTeam(Team team)
    {
        if (team == null)
        {
            throw new ArgumentNullException(nameof(team));
        }

        foreach (Team existing in m_teams)
        {
            if (existing.TeamId == team.TeamId ||
                string.Equals(existing.Name, team.Name, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("A team with that name or ID already exists.");
            }
        }

        m_teams.Add(team);
    }

    public void RemoveTeam(int teamId)
    {
        m_teams.RemoveAll(t => t.TeamId == teamId);
    }

    //Helper methods so the menu can look things up by ID
    public Team? FindTeam(int teamId)
    {
        return m_teams.FirstOrDefault(t => t.TeamId == teamId);
    }

    public Bowler? FindBowler(int bowlerId)
    {
        return m_teams.SelectMany(t => t.Bowlers).FirstOrDefault(b => b.BowlerId == bowlerId);
    }

    public List<Bowler> GetAllBowlers()
    {
        return m_teams.SelectMany(t => t.Bowlers).ToList();
    }

    //Teams sorted by total pins, highest first
    public List<Team> GetStandings()
    {
        return m_teams.OrderByDescending(t => t.GetTotalPins()).ToList();
    }

    public string GetReport()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("League Standings: " + Name);

        if (m_teams.Count == 0)
        {
            sb.AppendLine("  No teams in the league yet.");
        }
        else
        {
            sb.AppendLine(string.Format("{0,-6}{1,-22}{2,8}{3,6}{4,12}",
                "Rank", "Team", "Bowlers", "Avg", "Total Pins"));

            int rank = 1;
            foreach (Team t in GetStandings())
            {
                sb.AppendLine(string.Format("{0,-6}{1,-22}{2,8}{3,6}{4,12}",
                    rank, t.Name, t.Bowlers.Count, t.GetTeamAverage(), t.GetTotalPins()));
                rank++;
            }
        }

        return sb.ToString().TrimEnd();
    }

    public override string ToString()
    {
        return string.Format("{0} | Teams: {1}", Name, m_teams.Count);
    }
}
