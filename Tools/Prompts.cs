using ModelContextProtocol.Server;
using System.ComponentModel;
using MCPDemo.McpServer.Models;
using ModelContextProtocol.Protocol;

namespace MCPDemo.McpServer.Tools;

[McpServerPromptType]
public class MyPrompts()
{
    [McpServerPrompt(Name="GetDetails", Title="Get Issue Details")]
    [Description("Gets detailed information about a specific issue by its ID.")]
    public PromptMessage GetIssueDetails([Description("The ID of the issue to retrieve")] int id)
    {
        return new()
        {
            Role = Role.User,
            Content =  new TextContentBlock
            {
                Text = $"Get details for issue: {id}"
            }
        };
    }

    [McpServerPrompt(Name="ListIssues", Title="List Issue by a specific Status and Assigned User")]
    [Description("Lists all issues filtered by their status.")]
    public PromptMessage ListIssues()
    {
        return new()
        {
            Role = Role.User,
            Content = new TextContentBlock
            {
                Text = $"List all issues"
            }
        };
    }


    [McpServerPrompt(Name = "ChangeStatus", Title="Change the Status of the issue")]
    [Description("Changes the status of a specific issue by its ID.")]
    public PromptMessage ChangeStatus([Description("The ID of the issue to update")] int id, [Description("The new status of the issue")] IssueStatus status)
    {
        return new()
        {
            Role = Role.User,
            Content = new TextContentBlock 
            { 
                Text = $"Change status of issue {id} to {status}" 
            }
        };
    }

}