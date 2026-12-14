/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Handles all terminal input and output so the other classes never use
 * the Console. It shows the menus, reads and checks what the user
 * types, and calls the League, Team, Bowler, and Score classes to do
 * the work. Every add, change, or delete is made on the objects in
 * memory and then saved through the LeagueDatabase, which also hands out
 * the new IDs. If the database reports an error, the menu shows the
 * message and keeps running.
*/
using System.Data.SQLite;

public class MenuManager
{
    private readonly League m_league;
    private readonly LeagueDatabase m_database;

    public MenuManager(League league, LeagueDatabase database)
    {
        m_league = league;
        m_database = database;
    }

    // ------------------------------------------------------------
    // Main loop and menus
    // ------------------------------------------------------------

    public void Run()
    {
        try
        {
            bool running = true;
            while (running)
            {
                ShowMainMenu();
                int choice = ReadInt("Choose an option: ", 0, 4);

                try
                {
                    switch (choice)
                    {
                        case 1: ShowTeamMenu(); break;
                        case 2: ShowBowlerMenu(); break;
                        case 3: ShowScoreMenu(); break;
                        case 4: ShowReportMenu(); break;
                        case 0: running = false; break;
                    }
                }
                catch (SQLiteException ex)
                {
                    Console.WriteLine("\nDatabase error: " + ex.Message);
                    Console.WriteLine("Returning to the main menu.");
                }
            }

            Console.WriteLine("\nThanks for using Lane Ledger. Goodbye!");
        }
        catch (EndOfStreamException)
        {
            //Input ran out (for example, piped input ended), so exit cleanly
            Console.WriteLine("\nInput ended. Goodbye!");
        }
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\n===== Lane Ledger: " + m_league.Name + " =====");
        Console.WriteLine("1. Manage teams");
        Console.WriteLine("2. Manage bowlers");
        Console.WriteLine("3. Manage scores");
        Console.WriteLine("4. Reports");
        Console.WriteLine("0. Exit");
    }

    private void ShowTeamMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Manage Teams ---");
            Console.WriteLine("1. Add a team");
            Console.WriteLine("2. List teams");
            Console.WriteLine("3. Rename a team");
            Console.WriteLine("4. Delete a team");
            Console.WriteLine("0. Back");

            switch (ReadInt("Choose an option: ", 0, 4))
            {
                case 1: AddTeam(); break;
                case 2: ListTeams(); break;
                case 3: RenameTeam(); break;
                case 4: DeleteTeam(); break;
                case 0: back = true; break;
            }
        }
    }

    private void ShowBowlerMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Manage Bowlers ---");
            Console.WriteLine("1. Add a bowler");
            Console.WriteLine("2. Show the roster");
            Console.WriteLine("3. Edit a bowler");
            Console.WriteLine("4. Delete a bowler");
            Console.WriteLine("0. Back");

            switch (ReadInt("Choose an option: ", 0, 4))
            {
                case 1: AddBowler(); break;
                case 2: ShowRoster(); break;
                case 3: EditBowler(); break;
                case 4: DeleteBowler(); break;
                case 0: back = true; break;
            }
        }
    }

    private void ShowScoreMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Manage Scores ---");
            Console.WriteLine("1. Enter a score");
            Console.WriteLine("2. View a bowler's scores");
            Console.WriteLine("3. Correct a score");
            Console.WriteLine("4. Delete a score");
            Console.WriteLine("0. Back");

            switch (ReadInt("Choose an option: ", 0, 4))
            {
                case 1: EnterScore(); break;
                case 2: ViewScores(); break;
                case 3: CorrectScore(); break;
                case 4: DeleteScore(); break;
                case 0: back = true; break;
            }
        }
    }

    private void ShowReportMenu()
    {
        bool back = false;
        while (!back)
        {
            Console.WriteLine("\n--- Reports ---");
            Console.WriteLine("1. Roster");
            Console.WriteLine("2. Bowler report");
            Console.WriteLine("3. League standings");
            Console.WriteLine("4. Full league report");
            Console.WriteLine("0. Back");

            switch (ReadInt("Choose an option: ", 0, 4))
            {
                case 1: ShowRoster(); break;
                case 2: ShowBowlerReport(); break;
                case 3: ShowStandings(); break;
                case 4: ShowFullReport(); break;
                case 0: back = true; break;
            }
        }
    }

    // ------------------------------------------------------------
    // Teams
    // ------------------------------------------------------------

    private void AddTeam()
    {
        string name = ReadText("Team name: ");
        Team team = new Team(0, name);
        try
        {
            m_league.AddTeam(team);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Could not add the team: " + ex.Message);
            return;
        }

        try
        {
            m_database.AddTeam(team);
            Console.WriteLine("Added team " + team.Name + ".");
        }
        catch (SQLiteException)
        {
            //The save failed, so take the team back out of memory too
            m_league.RemoveTeam(team.TeamId);
            throw;
        }
    }

    private void ListTeams()
    {
        if (m_league.Teams.Count == 0)
        {
            Console.WriteLine("There are no teams yet.");
            return;
        }

        Console.WriteLine();
        foreach (Team team in m_league.Teams)
        {
            Console.WriteLine(string.Format("  ID {0}: {1}", team.TeamId, team));
        }
    }

    private void RenameTeam()
    {
        Team? team = PickTeam();
        if (team == null)
        {
            return;
        }

        string newName = ReadText("New team name: ");
        foreach (Team other in m_league.Teams)
        {
            if (other != team && string.Equals(other.Name, newName, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Another team already has that name.");
                return;
            }
        }

        string oldName = team.Name;
        team.Name = newName;
        try
        {
            m_database.UpdateTeam(team);
        }
        catch (SQLiteException)
        {
            team.Name = oldName;
            throw;
        }
        Console.WriteLine("Renamed " + oldName + " to " + team.Name + ".");
    }

    private void DeleteTeam()
    {
        Team? team = PickTeam();
        if (team == null)
        {
            return;
        }

        string warning = string.Format(
            "Deleting {0} also deletes its {1} bowler(s) and all of their scores. Continue?",
            team.Name, team.Bowlers.Count);
        if (!Confirm(warning))
        {
            Console.WriteLine("Nothing was deleted.");
            return;
        }

        m_database.DeleteTeam(team.TeamId);
        m_league.RemoveTeam(team.TeamId);
        Console.WriteLine("Deleted team " + team.Name + ".");
    }

    // ------------------------------------------------------------
    // Bowlers
    // ------------------------------------------------------------

    private void AddBowler()
    {
        Team? team = PickTeam();
        if (team == null)
        {
            return;
        }

        string name = ReadText("Bowler name: ");
        int average = ReadInt("Starting average (0-300): ", 0, 300);
        int typeChoice = ReadInt("Bowler type (1 = Regular, 2 = Substitute): ", 1, 2);
        string type = typeChoice == 1 ? "Regular" : "Substitute";

        Bowler bowler = CreateBowler(type, 0, name, average, team.TeamId);
        team.AddBowler(bowler);
        try
        {
            m_database.AddBowler(bowler);
        }
        catch (SQLiteException)
        {
            team.RemoveBowler(bowler.BowlerId);
            throw;
        }
        Console.WriteLine(string.Format("Added {0} ({1}) to {2}.", bowler.Name, bowler.GetBowlerType(), team.Name));
    }

    private void ShowRoster()
    {
        List<Bowler> bowlers = m_league.GetAllBowlers();
        if (bowlers.Count == 0)
        {
            Console.WriteLine("There are no bowlers yet.");
            return;
        }

        string format = "{0,-5}{1,-22}{2,-13}{3,-18}{4,5}{5,7}";
        Console.WriteLine();
        Console.WriteLine(string.Format(format, "ID", "Name", "Type", "Team", "Avg", "Hdcp"));
        Console.WriteLine(new string('-', 70));

        foreach (Team team in m_league.Teams)
        {
            //Each bowler is a Bowler, but the right handicap rule runs for each type
            foreach (Bowler bowler in team.Bowlers)
            {
                Console.WriteLine(string.Format(format, bowler.BowlerId, bowler.Name,
                    bowler.GetBowlerType(), team.Name, bowler.CalculateAverage(),
                    bowler.CalculateHandicap()));
            }
        }
    }

    private void EditBowler()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null)
        {
            return;
        }

        Console.WriteLine("\nEditing " + bowler.Name);
        Console.WriteLine("1. Name");
        Console.WriteLine("2. Starting average");
        Console.WriteLine("3. Team");
        Console.WriteLine("4. Bowler type");
        Console.WriteLine("0. Cancel");

        switch (ReadInt("What would you like to change? ", 0, 4))
        {
            case 1:
                bowler.Name = ReadText("New name: ");
                m_database.UpdateBowler(bowler);
                Console.WriteLine("Name changed to " + bowler.Name + ".");
                break;
            case 2:
                bowler.StartingAverage = ReadInt("New starting average (0-300): ", 0, 300);
                m_database.UpdateBowler(bowler);
                Console.WriteLine("Starting average changed to " + bowler.StartingAverage + ".");
                break;
            case 3:
                MoveBowler(bowler);
                break;
            case 4:
                ChangeBowlerType(bowler);
                break;
        }
    }

    private void MoveBowler(Bowler bowler)
    {
        Team? newTeam = PickTeam();
        if (newTeam == null)
        {
            return;
        }

        Team? oldTeam = m_league.FindTeam(bowler.TeamId);
        if (oldTeam == newTeam)
        {
            Console.WriteLine(bowler.Name + " is already on that team.");
            return;
        }

        if (oldTeam != null)
        {
            oldTeam.RemoveBowler(bowler.BowlerId);
        }
        newTeam.AddBowler(bowler);
        m_database.UpdateBowler(bowler);
        Console.WriteLine(string.Format("Moved {0} to {1}.", bowler.Name, newTeam.Name));
    }

    //A bowler's type is the class they are, so changing it means making a
    //new object of the other class and carrying the scores over
    private void ChangeBowlerType(Bowler bowler)
    {
        Team? team = m_league.FindTeam(bowler.TeamId);
        if (team == null)
        {
            return;
        }

        string oldType = bowler.GetBowlerType();
        string newType = oldType == "Regular" ? "Substitute" : "Regular";
        if (!Confirm(string.Format("Change {0} from {1} to {2}?", bowler.Name, oldType, newType)))
        {
            Console.WriteLine("Nothing was changed.");
            return;
        }

        Bowler replacement = CreateBowler(newType, bowler.BowlerId, bowler.Name,
            bowler.StartingAverage, bowler.TeamId);
        foreach (Score score in bowler.Scores)
        {
            replacement.AddScore(score);
        }

        team.RemoveBowler(bowler.BowlerId);
        team.AddBowler(replacement);
        m_database.UpdateBowler(replacement);
        Console.WriteLine(string.Format("{0} is now a {1} bowler.", replacement.Name, newType));
    }

    private void DeleteBowler()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null)
        {
            return;
        }

        if (!Confirm(string.Format("Delete {0} and all of their scores?", bowler.Name)))
        {
            Console.WriteLine("Nothing was deleted.");
            return;
        }

        m_database.DeleteBowler(bowler.BowlerId);
        Team? team = m_league.FindTeam(bowler.TeamId);
        if (team != null)
        {
            team.RemoveBowler(bowler.BowlerId);
        }
        Console.WriteLine("Deleted " + bowler.Name + ".");
    }

    //Builds the right kind of Bowler from the type name
    private Bowler CreateBowler(string type, int bowlerId, string name, int average, int teamId)
    {
        if (type == "Substitute")
        {
            return new SubstituteBowler(bowlerId, name, average, teamId);
        }
        return new RegularBowler(bowlerId, name, average, teamId);
    }

    // ------------------------------------------------------------
    // Scores
    // ------------------------------------------------------------

    private void EnterScore()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null)
        {
            return;
        }

        int week = ReadInt("Week number (1-52): ", 1, 52);
        int game = ReadInt("Game number (1-3): ", 1, 3);
        int pins = ReadInt("Pins (0-300): ", 0, 300);

        Score score = new Score(bowler.BowlerId, week, game, pins);
        try
        {
            bowler.AddScore(score);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Could not add the score: " + ex.Message);
            return;
        }

        try
        {
            m_database.AddScore(score);
            Console.WriteLine(string.Format("Saved for {0}: {1}", bowler.Name, score));
        }
        catch (SQLiteException)
        {
            bowler.RemoveScore(score.ScoreId);
            throw;
        }
    }

    private void ViewScores()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null)
        {
            return;
        }

        ListScores(bowler);
    }

    private void CorrectScore()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null || !ListScores(bowler))
        {
            return;
        }

        Score? score = PickScore(bowler);
        if (score == null)
        {
            return;
        }

        int oldPins = score.Pins;
        score.Pins = ReadInt("New pins (0-300): ", 0, 300);
        m_database.UpdateScore(score);
        Console.WriteLine(string.Format("Changed {0} from {1} to {2}.", score, oldPins, score.Pins));
    }

    private void DeleteScore()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null || !ListScores(bowler))
        {
            return;
        }

        Score? score = PickScore(bowler);
        if (score == null)
        {
            return;
        }

        if (!Confirm("Delete " + score + "?"))
        {
            Console.WriteLine("Nothing was deleted.");
            return;
        }

        m_database.DeleteScore(score.ScoreId);
        bowler.RemoveScore(score.ScoreId);
        Console.WriteLine("Score deleted.");
    }

    //Prints a bowler's scores with their IDs. Returns false if there are none.
    private bool ListScores(Bowler bowler)
    {
        if (bowler.Scores.Count == 0)
        {
            Console.WriteLine(bowler.Name + " has no scores yet.");
            return false;
        }

        Console.WriteLine("\nScores for " + bowler.Name + ":");
        foreach (Score score in bowler.Scores)
        {
            Console.WriteLine(string.Format("  ID {0}: {1}", score.ScoreId, score));
        }
        return true;
    }

    private Score? PickScore(Bowler bowler)
    {
        int id = ReadInt("Enter the score ID (0 to cancel): ", 0, 99999);
        if (id == 0)
        {
            return null;
        }

        Score? score = bowler.Scores.FirstOrDefault(s => s.ScoreId == id);
        if (score == null)
        {
            Console.WriteLine("No score with that ID.");
        }
        return score;
    }

    // ------------------------------------------------------------
    // Reports
    // ------------------------------------------------------------

    private void ShowBowlerReport()
    {
        Bowler? bowler = PickBowler();
        if (bowler == null)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine(bowler.GetReport());
    }

    private void ShowStandings()
    {
        Console.WriteLine();
        Console.WriteLine(m_league.GetReport());
    }

    //League, Team, and Bowler all implement IReportable, so one list can
    //hold all of them and each GetReport call runs the right version
    private void ShowFullReport()
    {
        List<IReportable> reports = new List<IReportable>();
        reports.Add(m_league);
        foreach (Team team in m_league.Teams)
        {
            reports.Add(team);
            foreach (Bowler bowler in team.Bowlers)
            {
                reports.Add(bowler);
            }
        }

        foreach (IReportable report in reports)
        {
            Console.WriteLine();
            Console.WriteLine(report.GetReport());
        }
    }

    // ------------------------------------------------------------
    // Picking records, making IDs, and reading input
    // ------------------------------------------------------------

    private Team? PickTeam()
    {
        if (m_league.Teams.Count == 0)
        {
            Console.WriteLine("There are no teams yet. Add a team first.");
            return null;
        }

        ListTeams();
        int id = ReadInt("Enter the team ID (0 to cancel): ", 0, 9999);
        if (id == 0)
        {
            return null;
        }

        Team? team = m_league.FindTeam(id);
        if (team == null)
        {
            Console.WriteLine("No team with that ID.");
        }
        return team;
    }

    private Bowler? PickBowler()
    {
        if (m_league.GetAllBowlers().Count == 0)
        {
            Console.WriteLine("There are no bowlers yet. Add a bowler first.");
            return null;
        }

        ShowRoster();
        int id = ReadInt("Enter the bowler ID (0 to cancel): ", 0, 9999);
        if (id == 0)
        {
            return null;
        }

        Bowler? bowler = m_league.FindBowler(id);
        if (bowler == null)
        {
            Console.WriteLine("No bowler with that ID.");
        }
        return bowler;
    }

    //Keeps asking until the user types a whole number in the range
    private int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();
            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine(string.Format("Please enter a whole number from {0} to {1}.", min, max));
        }
    }

    //Keeps asking until the user types something that is not blank
    private string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = ReadLine();
            if (input.Length > 0)
            {
                return input;
            }
            Console.WriteLine("That cannot be blank.");
        }
    }

    private bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write(prompt + " (y/n): ");
            string input = ReadLine().ToLower();
            if (input == "y" || input == "yes")
            {
                return true;
            }
            if (input == "n" || input == "no")
            {
                return false;
            }
            Console.WriteLine("Please type y or n.");
        }
    }

    private string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line == null)
        {
            throw new EndOfStreamException();
        }
        return line.Trim();
    }
}
