using System.ComponentModel;

namespace MCPDemo.McpServer.Models;

public enum IssueStatus
{
    Open,
    InProgress,
    Resolved,
    Closed
}

public class Issue
{
    [Description("The unique identifier for the issue.")]
    public int Id { get; set; }
    [Description("The name or title of the issue.")]
    public string Name { get; set; } = string.Empty;
    [Description("The detailed description of the issue.")]
    public string Description { get; set; } = string.Empty;
    [Description("The current status of the issue.")]
    public IssueStatus Status { get; set; } = IssueStatus.Open;
    [Description("The date and time when the issue was created.")]
    public DateTime CreatedDate { get; set; }
    [Description("The date and time when the issue was last updated.")]
    public DateTime UpdatedDate { get; set; }
    [Description("The list of comments associated with the issue.")]
    public List<string> Comments { get; set; } = new List<string>();
}

public class IssueList
{
    [Description("The list of issues.")]
    public List<Issue> Issues { get; set; } = new List<Issue>();
    [Description("The total count of issues.")]
    public int Count => Issues.Count;
}
