using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Move : AgentCommand
{
    public override string Name => "mv";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            var from = task.Arguments[0];
            var to = task.Arguments[1];
            
            var attr = File.GetAttributes(from);
            if ((attr & FileAttributes.Directory) == FileAttributes.Directory)
            {
                Utils.MoveDirectory(from, to);
                result = $"Directory {from} moved to {to}";
            }
            else
            {
                Utils.MoveDirectory(from, to);
                result = $"File {from} moved to {to}";
            }
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }

        return Responses.TaskResponse(task.Id, result);
    }
}