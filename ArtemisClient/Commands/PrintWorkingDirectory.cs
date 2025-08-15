using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class PrintWorkingDirectory : AgentCommand
{
    public override string Name => "pwd";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            result = Directory.GetCurrentDirectory();
        }
        catch (Exception e)
        {
            result = "Exception occurred: " + e.StackTrace;
        }

        return Responses.TaskResponse(task.Id, result);
    }
}