using System.Text;
using System.Text.Json;
using MCPDemo.McpServer.Services;
using MCPDemo.McpServer.Models;
using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MCPDemo.McpServer.Tools;

[McpServerToolType]
public class IssuesTools
{
    private readonly ApiService _apiService;

    public IssuesTools(ApiService apiService)
    {
        _apiService = apiService;
    }

    [Description("Retrieve all issues")]
    [McpServerTool(Name = "GetAllIssues", Title = "Get All Issues", ReadOnly = true, UseStructuredContent = true)]
    public IssueList GetAllIssues()
    {
        var result = _apiService.GetAllIssuesAsync(null).Result;
        return new IssueList { Issues = result };
    }
    
    [Description("Retrieve an issue by its unique identifier.")]
    [McpServerTool(Name = "GetIssueById", Title = "Get Issue", ReadOnly = true, UseStructuredContent = true)]
    public Issue GetIssue([Description("The unique identifier of the issue.")] int id)
    {
        var issue = _apiService.GetIssueByIdAsync(id).Result;
        if (issue == null)
        {
            throw new Exception($"Issue with ID {id} not found.");
        }
        return issue;
    }

    [Description("Change the status of an issue.")]
    [McpServerTool(Name = "ChangeIssueStatus", Title = "Change Issue Status", ReadOnly = false, UseStructuredContent = true)]
    public Issue ChangeStatus([Description("The unique identifier of the issue.")] int id, [Description("The new status to set for the issue.")] IssueStatus newStatus)
    {
        var updatedIssue = _apiService.UpdateIssueStatusAsync(id, newStatus).Result;
        if (updatedIssue == null)
        {
            throw new Exception($"Failed to update issue with ID {id}.");
        }
        return updatedIssue;
    }

    [Description("Add a comment to an issue.")]
    [McpServerTool(Name = "AddCommentToIssue", Title = "Add Comment to Issue", ReadOnly = false, UseStructuredContent = true)]
    public Issue AddComment([Description("The unique identifier of the issue.")] int id, [Description("The comment to add to the issue.")] string comment)
    {
        var updatedIssue = _apiService.AddCommentAsync(id, comment).Result;
        if (updatedIssue == null)
        {
            throw new Exception($"Failed to update issue with ID {id}.");
        }
        return updatedIssue;
    }
    
}