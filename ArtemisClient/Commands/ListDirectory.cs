using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class ListDirectory : AgentCommand
{
    public override string Name => "ls";
    
    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            var path = (task.Arguments == null || task.Arguments.Length == 0 ) ? Directory.GetCurrentDirectory() : task.Arguments[0];
            var files = Directory.GetFiles(path);
            var directories = Directory.GetDirectories(path);
            var results = files.Select(file => "F: " + file).ToList();
            results.AddRange(directories.Select(dir => "D: " + dir));

            result = results.Aggregate("", (current, res) => current + (res + "\n"));
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }

        return Responses.TaskResponse(task.Id, result);
    }
    
}