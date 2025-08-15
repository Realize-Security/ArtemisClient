using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Shell : AgentCommand
{
    public override string Name => "shell";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            var args = string.Join(" ", task.Arguments);
            result = Internal.Execute.ExecuteCommand(@"C:\Windows\System32\cmd.exe", $"/c {args}");
            if (result.Length == 0 || result == null)
            {
                result = "Command completed";
            }
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }
        return Responses.TaskResponse(task.Id, result);
    }
}