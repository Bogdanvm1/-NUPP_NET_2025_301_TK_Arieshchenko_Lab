namespace LibrarySystem.Common.Models;

public class Magazine : Item
{
    public int IssueNumber { get; set; }
    public string Publisher { get; set; }
    public bool IsMonthly { get; set; }
}