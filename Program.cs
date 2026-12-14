/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 3 - Class Implementation
 *
 * Main application class for Lane Ledger, a bowling league score
 * tracker. It creates the League, fills it with a little sample data so
 * there is something to look at, and hands control to the MenuManager.
 * The sample data is temporary: in Week 4 the league will be loaded
 * from the SQLite database instead.
*/
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Lane Ledger: Bowling League Score Tracker");
        Console.WriteLine("Torren Moore, SDC320L Course Project (Phase #1)");

        League league = new League("Tuesday Night Mixed League");
        LoadSampleData(league);

        MenuManager menu = new MenuManager(league);
        menu.Run();
    }

    private static void LoadSampleData(League league)
    {
        Team pinPals = new Team(1, "Pin Pals");
        Team gutterGang = new Team(2, "Gutter Gang");
        league.AddTeam(pinPals);
        league.AddTeam(gutterGang);

        Bowler alex = new RegularBowler(1, "Alex Rivera", 165, 1);
        Bowler jordan = new RegularBowler(2, "Jordan Blake", 142, 1);
        Bowler sam = new RegularBowler(3, "Sam Ortiz", 178, 2);
        Bowler casey = new SubstituteBowler(4, "Casey Nguyen", 120, 2);

        pinPals.AddBowler(alex);
        pinPals.AddBowler(jordan);
        gutterGang.AddBowler(sam);
        gutterGang.AddBowler(casey);

        int scoreId = 1;
        AddWeek(alex, 1, new int[] { 172, 158, 190 }, ref scoreId);
        AddWeek(alex, 2, new int[] { 165, 201, 149 }, ref scoreId);
        AddWeek(jordan, 1, new int[] { 138, 150, 127 }, ref scoreId);
        AddWeek(jordan, 2, new int[] { 144, 133, 160 }, ref scoreId);
        AddWeek(sam, 1, new int[] { 185, 176, 192 }, ref scoreId);
        AddWeek(sam, 2, new int[] { 170, 188, 179 }, ref scoreId);
        AddWeek(casey, 2, new int[] { 118, 131, 109 }, ref scoreId);
    }

    //Adds one week of games (three scores) for a bowler
    private static void AddWeek(Bowler bowler, int week, int[] pins, ref int scoreId)
    {
        for (int game = 0; game < pins.Length; game++)
        {
            bowler.AddScore(new Score(scoreId, bowler.BowlerId, week, game + 1, pins[game]));
            scoreId++;
        }
    }
}
