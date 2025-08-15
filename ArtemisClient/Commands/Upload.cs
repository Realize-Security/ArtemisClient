using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Upload : AgentCommand
{
    // From C2 to agent
    public override string Name => "upload";

    public override TaskResponse Execute(AgentTask task)
    {
        string result, path, fileId;

        if (task.Arguments is null || task.Arguments.Length < 2)
        {
            result = "Missing parameters";
        }
        else
        {
            path = task.Arguments[0];
            fileId = task.Arguments[1];
            try
            {
                var data = API.ApiClient.GetFile(fileId);
                if (data.Result is not null || data.Result.Length == 0)
                {
                    File.WriteAllBytes(path, data.Result);
                    result = $"File created: {path}";
                }
                else
                {
                    result = "Downloaded file was null or empty";
                }
            }
            catch (Exception e)
            {
                result = "Exception: +" + e.StackTrace;
            }
        }
        return Responses.TaskResponse(task.Id, result);
    }
}