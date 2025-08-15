using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Run : AgentCommand
{
    public override string Name => "run";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        var fileName = task.Arguments[0];
        var cmdArgs = string.Join(" ", task.Arguments.Skip(1));

        result = Internal.Execute.ExecuteCommand(fileName, cmdArgs);

        return Responses.TaskResponse(task.Id, result);
    }
}