/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * All SQLite work for Lane Ledger lives in this class. It opens (or
 * creates) the database file, creates the Teams, Bowlers, and Scores
 * tables, does the add/update/delete work for each table, and loads the
 * whole League object tree (League, Teams, Bowlers, Scores) back out of
 * the tables when the program starts. No other class touches SQL.
 *
 * Tables (from the Part 2 design):
 *   Teams   (TeamId PK, TeamName UNIQUE)
 *   Bowlers (BowlerId PK, Name, BowlerType, StartingAverage, TeamId FK)
 *   Scores  (ScoreId PK, BowlerId FK, WeekNumber, GameNumber, Pins,
 *            UNIQUE(BowlerId, WeekNumber, GameNumber))
 * Foreign keys use ON DELETE CASCADE, so deleting a team removes its
 * bowlers and their scores. Every value goes in through a parameter.
*/
using System.Data.SQLite;

public class LeagueDatabase
{
    private readonly SQLiteConnection m_connection;

    public LeagueDatabase(string fileName)
    {
        m_connection = new SQLiteConnection("Data Source=" + fileName);
        m_connection.Open();

        //SQLite does not enforce foreign keys unless this is turned on
        Execute("PRAGMA foreign_keys = ON;");
        CreateTables();
    }

    public void Close()
    {
        m_connection.Close();
    }

    private void CreateTables()
    {
        Execute(@"CREATE TABLE IF NOT EXISTS Teams (
                      TeamId INTEGER PRIMARY KEY,
                      TeamName TEXT NOT NULL UNIQUE)");

        Execute(@"CREATE TABLE IF NOT EXISTS Bowlers (
                      BowlerId INTEGER PRIMARY KEY,
                      Name TEXT NOT NULL,
                      BowlerType TEXT NOT NULL,
                      StartingAverage INTEGER NOT NULL,
                      TeamId INTEGER NOT NULL,
                      FOREIGN KEY (TeamId) REFERENCES Teams(TeamId) ON DELETE CASCADE)");

        Execute(@"CREATE TABLE IF NOT EXISTS Scores (
                      ScoreId INTEGER PRIMARY KEY,
                      BowlerId INTEGER NOT NULL,
                      WeekNumber INTEGER NOT NULL,
                      GameNumber INTEGER NOT NULL,
                      Pins INTEGER NOT NULL,
                      UNIQUE (BowlerId, WeekNumber, GameNumber),
                      FOREIGN KEY (BowlerId) REFERENCES Bowlers(BowlerId) ON DELETE CASCADE)");
    }

    // ------------------------------------------------------------
    // Teams
    // ------------------------------------------------------------

    //Adds the team and stores the new ID on the Team object
    public void AddTeam(Team team)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            "INSERT INTO Teams (TeamName) VALUES (@name); SELECT last_insert_rowid();", m_connection))
        {
            command.Parameters.AddWithValue("@name", team.Name);
            team.TeamId = Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public void UpdateTeam(Team team)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            "UPDATE Teams SET TeamName = @name WHERE TeamId = @id", m_connection))
        {
            command.Parameters.AddWithValue("@name", team.Name);
            command.Parameters.AddWithValue("@id", team.TeamId);
            command.ExecuteNonQuery();
        }
    }

    //Deleting a team also deletes its bowlers and their scores (cascade)
    public void DeleteTeam(int teamId)
    {
        DeleteById("DELETE FROM Teams WHERE TeamId = @id", teamId);
    }

    // ------------------------------------------------------------
    // Bowlers
    // ------------------------------------------------------------

    //Adds the bowler and stores the new ID on the Bowler object
    public void AddBowler(Bowler bowler)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            @"INSERT INTO Bowlers (Name, BowlerType, StartingAverage, TeamId)
              VALUES (@name, @type, @average, @teamId);
              SELECT last_insert_rowid();", m_connection))
        {
            command.Parameters.AddWithValue("@name", bowler.Name);
            command.Parameters.AddWithValue("@type", bowler.GetBowlerType());
            command.Parameters.AddWithValue("@average", bowler.StartingAverage);
            command.Parameters.AddWithValue("@teamId", bowler.TeamId);
            bowler.BowlerId = Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public void UpdateBowler(Bowler bowler)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            @"UPDATE Bowlers
              SET Name = @name, BowlerType = @type, StartingAverage = @average, TeamId = @teamId
              WHERE BowlerId = @id", m_connection))
        {
            command.Parameters.AddWithValue("@name", bowler.Name);
            command.Parameters.AddWithValue("@type", bowler.GetBowlerType());
            command.Parameters.AddWithValue("@average", bowler.StartingAverage);
            command.Parameters.AddWithValue("@teamId", bowler.TeamId);
            command.Parameters.AddWithValue("@id", bowler.BowlerId);
            command.ExecuteNonQuery();
        }
    }

    //Deleting a bowler also deletes their scores (cascade)
    public void DeleteBowler(int bowlerId)
    {
        DeleteById("DELETE FROM Bowlers WHERE BowlerId = @id", bowlerId);
    }

    // ------------------------------------------------------------
    // Scores
    // ------------------------------------------------------------

    //Adds the score and stores the new ID on the Score object
    public void AddScore(Score score)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            @"INSERT INTO Scores (BowlerId, WeekNumber, GameNumber, Pins)
              VALUES (@bowlerId, @week, @game, @pins);
              SELECT last_insert_rowid();", m_connection))
        {
            command.Parameters.AddWithValue("@bowlerId", score.BowlerId);
            command.Parameters.AddWithValue("@week", score.WeekNumber);
            command.Parameters.AddWithValue("@game", score.GameNumber);
            command.Parameters.AddWithValue("@pins", score.Pins);
            score.ScoreId = Convert.ToInt32(command.ExecuteScalar());
        }
    }

    public void UpdateScore(Score score)
    {
        using (SQLiteCommand command = new SQLiteCommand(
            "UPDATE Scores SET Pins = @pins WHERE ScoreId = @id", m_connection))
        {
            command.Parameters.AddWithValue("@pins", score.Pins);
            command.Parameters.AddWithValue("@id", score.ScoreId);
            command.ExecuteNonQuery();
        }
    }

    public void DeleteScore(int scoreId)
    {
        DeleteById("DELETE FROM Scores WHERE ScoreId = @id", scoreId);
    }

    // ------------------------------------------------------------
    // Loading
    // ------------------------------------------------------------

    //True when there are no teams saved yet (used to decide on sample data)
    public bool IsEmpty()
    {
        using (SQLiteCommand command = new SQLiteCommand("SELECT COUNT(*) FROM Teams", m_connection))
        {
            return Convert.ToInt32(command.ExecuteScalar()) == 0;
        }
    }

    //Reads all three tables and builds the League with its Teams, Bowlers, and Scores
    public League LoadLeague(string leagueName)
    {
        League league = new League(leagueName);

        using (SQLiteCommand command = new SQLiteCommand(
            "SELECT TeamId, TeamName FROM Teams ORDER BY TeamId", m_connection))
        using (SQLiteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                league.AddTeam(new Team(reader.GetInt32(0), reader.GetString(1)));
            }
        }

        using (SQLiteCommand command = new SQLiteCommand(
            "SELECT BowlerId, Name, BowlerType, StartingAverage, TeamId FROM Bowlers ORDER BY BowlerId",
            m_connection))
        using (SQLiteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                int bowlerId = reader.GetInt32(0);
                string name = reader.GetString(1);
                string type = reader.GetString(2);
                int average = reader.GetInt32(3);
                int teamId = reader.GetInt32(4);

                Bowler bowler;
                if (type == "Substitute")
                {
                    bowler = new SubstituteBowler(bowlerId, name, average, teamId);
                }
                else
                {
                    bowler = new RegularBowler(bowlerId, name, average, teamId);
                }

                Team? team = league.FindTeam(teamId);
                if (team != null)
                {
                    team.AddBowler(bowler);
                }
            }
        }

        using (SQLiteCommand command = new SQLiteCommand(
            "SELECT ScoreId, BowlerId, WeekNumber, GameNumber, Pins FROM Scores ORDER BY ScoreId",
            m_connection))
        using (SQLiteDataReader reader = command.ExecuteReader())
        {
            while (reader.Read())
            {
                Bowler? bowler = league.FindBowler(reader.GetInt32(1));
                if (bowler != null)
                {
                    bowler.AddScore(new Score(reader.GetInt32(0), reader.GetInt32(1),
                        reader.GetInt32(2), reader.GetInt32(3), reader.GetInt32(4)));
                }
            }
        }

        return league;
    }

    // ------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------

    private void Execute(string sql)
    {
        using (SQLiteCommand command = new SQLiteCommand(sql, m_connection))
        {
            command.ExecuteNonQuery();
        }
    }

    private void DeleteById(string sql, int id)
    {
        using (SQLiteCommand command = new SQLiteCommand(sql, m_connection))
        {
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
    }
}
