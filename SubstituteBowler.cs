/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Represents someone who fills in when a regular bowler cannot play.
 * Derived from Bowler. The handicap is 80 percent of (BaseScore minus
 * the STARTING average), rounded down, with a minimum of 0. Unlike a
 * RegularBowler, it never changes as scores are entered, which is what
 * makes the same CalculateHandicap call behave differently here.
*/
public class SubstituteBowler : Bowler
{
    public SubstituteBowler(int bowlerId, string name, int startingAverage, int teamId)
        : base(bowlerId, name, startingAverage, teamId)
    {
    }

    public override int CalculateHandicap()
    {
        int difference = BaseScore - StartingAverage;
        if (difference <= 0)
        {
            return 0;
        }
        return (difference * 8) / 10;
    }

    public override string GetBowlerType()
    {
        return "Substitute";
    }
}
