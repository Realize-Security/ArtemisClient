namespace ArtemisClient.Models;

public abstract class AgentCommand
{
    public abstract string Name { get; }

    public abstract TaskResponse Execute(AgentTask task);
}