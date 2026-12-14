/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Represents a full member of a team. Derived from Bowler. The
 * handicap is 90 percent of (BaseScore minus the bowler's current
 * average), rounded down, with a minimum of 0. Because it uses the
 * current average, the handicap changes as new scores are entered.
*/
public class RegularBowler : Bowler
{
    public RegularBowler(int bowlerId, string name, int startingAverage, int teamId)
        : base(bowlerId, name, startingAverage, teamId)
    {
    }

    public override int CalculateHandicap()
    {
        int difference = BaseScore - CalculateAverage();
        if (difference <= 0)
        {
            return 0;
        }
        return (difference * 9) / 10;
    }

    public override string GetBowlerType()
    {
        return "Regular";
    }
}
