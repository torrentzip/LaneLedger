/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Represents one game score for one bowler in one week. A Score
 * belongs to a Bowler (composition) and has no meaning on its own.
 * The setters check the values so a Score can never hold a week below
 * 1, a game number outside 1 to 3, or pins outside 0 to 300.
 * ToString is overridden to print the score as text.
*/
public class Score
{
    private int m_weekNumber;
    private int m_gameNumber;
    private int m_pins;

    public int ScoreId { get; set; }
    public int BowlerId { get; set; }

    public int WeekNumber
    {
        get { return m_weekNumber; }
        set
        {
            if (value < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Week number must be 1 or higher.");
            }
            m_weekNumber = value;
        }
    }

    public int GameNumber
    {
        get { return m_gameNumber; }
        set
        {
            if (value < 1 || value > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Game number must be 1 to 3.");
            }
            m_gameNumber = value;
        }
    }

    public int Pins
    {
        get { return m_pins; }
        set
        {
            if (value < 0 || value > 300)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Pins must be 0 to 300.");
            }
            m_pins = value;
        }
    }

    //Constructor used when loading a score that was already saved
    public Score(int scoreId, int bowlerId, int weekNumber, int gameNumber, int pins)
    {
        ScoreId = scoreId;
        BowlerId = bowlerId;
        WeekNumber = weekNumber;
        GameNumber = gameNumber;
        Pins = pins;
    }

    //Constructor used for a new score that has not been saved yet (ScoreId 0)
    public Score(int bowlerId, int weekNumber, int gameNumber, int pins)
        : this(0, bowlerId, weekNumber, gameNumber, pins)
    {
    }

    public override string ToString()
    {
        return string.Format("Week {0}, Game {1}: {2}", WeekNumber, GameNumber, Pins);
    }
}
