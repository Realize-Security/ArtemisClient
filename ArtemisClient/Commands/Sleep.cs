using ArtemisClient.Common;
using ArtemisClient.Config;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Sleep : AgentCommand
{
    public override string Name => "sleep";

    public override TaskResponse Execute(AgentTask task)
    {
        string response;
        if (task.Arguments is null || task.Arguments.Length == 0)
        {
            response = "Sleep requires an argument";
        }
        else
        {
            try
            {
                var newTimer = Int32.Parse(task.Arguments[0]);
                Artemis.Config = new AgentConfig()
                {
                    Sleep = newTimer,
                    SleepSeconds = 1000*newTimer
                };
                response = "Sleep loop set to: " + task.Arguments[0] + " seconds.";
            }
            catch (Exception e)
            {
                response = "Error parsing argument: " + e.StackTrace;
            }
        }

        return Responses.TaskResponse(task.Id, response);
    }
}