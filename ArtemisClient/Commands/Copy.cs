using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Copy : AgentCommand
{
    public override string Name => "cp";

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
                Utils.CopyDirectory(from, to);
                result = $"Directory {from} copied to {to}";
            }
            else
            {
                Utils.CopyFile(from, to);
                result = $"File {from} copied to {to}";
            }
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }

        return Responses.TaskResponse(task.Id, result);
    }
}