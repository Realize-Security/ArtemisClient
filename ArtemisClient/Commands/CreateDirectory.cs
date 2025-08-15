using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class CreateDirectory : AgentCommand
{
    public override string Name => "mkdir";

    public override TaskResponse Execute(AgentTask task)
    {
        string path;
        string result;

        if (task.Arguments is null || task.Arguments.Length == 0)
        {
            path = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        }
        else
        {
            path = task.Arguments[0];
        }

        try
        {
            var dir = Directory.CreateDirectory(path);
            result = "Created: " + dir.Name;
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }

        return Responses.TaskResponse(task.Id, result);
    }
    
}