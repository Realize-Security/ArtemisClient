using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class KillAbort : AgentCommand
{
    public override string Name => "kill-abort";

    public override TaskResponse Execute(AgentTask task)
    {
        var result = "Delete failed";
        try
        {
            if (Utils.SelDestruct())
                Environment.Exit(-1);
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }
        return Responses.TaskResponse(task.Id, result);
    }
}