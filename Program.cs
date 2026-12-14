/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Main application class for Lane Ledger, a bowling league score
 * tracker. It opens the SQLite database (LaneLedger.db), adds a little
 * sample data the very first time when the database is empty, loads the
 * League from the database, and hands control to the MenuManager.
 * Everything entered in the menus is saved, so it is still there the
 * next time the program runs.
*/
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Lane Ledger: Bowling League Score Tracker");
        Console.WriteLine("Torren Moore, SDC320L Course Project (Phase #2)");

        LeagueDatabase database = new LeagueDatabase("LaneLedger.db");

        if (database.IsEmpty())
        {
            LoadSampleData(database);
        }

        League league = database.LoadLeague("Tuesday Night Mixed League");

        MenuManager menu = new MenuManager(league, database);
        menu.Run();

        database.Close();
    }

    //Saves a few teams, bowlers, and scores so a new database has something in it
    private static void LoadSampleData(LeagueDatabase database)
    {
        Team pinPals = new Team(0, "Pin Pals");
        Team gutterGang = new Team(0, "Gutter Gang");
        database.AddTeam(pinPals);
        database.AddTeam(gutterGang);

        Bowler alex = new RegularBowler(0, "Alex Rivera", 165, pinPals.TeamId);
        Bowler jordan = new RegularBowler(0, "Jordan Blake", 142, pinPals.TeamId);
        Bowler sam = new RegularBowler(0, "Sam Ortiz", 178, gutterGang.TeamId);
        Bowler casey = new SubstituteBowler(0, "Casey Nguyen", 120, gutterGang.TeamId);
        database.AddBowler(alex);
        database.AddBowler(jordan);
        database.AddBowler(sam);
        database.AddBowler(casey);

        AddWeek(database, alex, 1, new int[] { 172, 158, 190 });
        AddWeek(database, alex, 2, new int[] { 165, 201, 149 });
        AddWeek(database, jordan, 1, new int[] { 138, 150, 127 });
        AddWeek(database, jordan, 2, new int[] { 144, 133, 160 });
        AddWeek(database, sam, 1, new int[] { 185, 176, 192 });
        AddWeek(database, sam, 2, new int[] { 170, 188, 179 });
        AddWeek(database, casey, 2, new int[] { 118, 131, 109 });
    }

    private static void AddWeek(LeagueDatabase database, Bowler bowler, int week, int[] pins)
    {
        for (int game = 0; game < pins.Length; game++)
        {
            database.AddScore(new Score(bowler.BowlerId, week, game + 1, pins[game]));
        }
    }
}
