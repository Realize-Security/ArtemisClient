using System.Security.Principal;
using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class WhoAmI : AgentCommand
{
    public override string Name => "whoami";

    public override TaskResponse Execute(AgentTask task)
    {
        var identity = WindowsIdentity.GetCurrent();
        return Responses.TaskResponse(task.Id, identity.Name);
    }
}