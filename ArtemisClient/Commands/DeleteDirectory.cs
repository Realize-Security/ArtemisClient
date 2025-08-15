using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class DeleteDirectory : AgentCommand
{
    public override string Name => "rmdir";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;

        if (task.Arguments is null || task.Arguments.Length == 0)
        {
            result = "Missing path";
        }
        else
        {
            try
            {
                Directory.Delete(task.Arguments[0], true);
                result = "Deleted : " + task.Arguments;
            }
            catch (Exception e)
            {
                result = "Exception: " + e.StackTrace;
            }
        }

        return Responses.TaskResponse(task.Id, result);
    }
}