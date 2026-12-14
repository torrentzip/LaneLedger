/*******************************************************************
 * Name: Torren Moore
 * Date: 12/13/2026
 * Assignment: SDC320L Course Project, Part 4 - Database Implementation
 *
 * Interface for any class that can produce a printable report for the
 * terminal window. An interface holds no data, so each class that
 * implements it keeps its own fields. Implemented by Bowler, Team, and
 * League so the menu code can print any of them the same way.
*/
public interface IReportable
{
    string GetReport();
}
