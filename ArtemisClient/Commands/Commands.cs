using System.Reflection;
using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Commands
{
    private List<AgentTask> _requestsList;
    private List<TaskResponse> _responseList;
    private static List<AgentCommand> _commands = new();

    public Commands(List<AgentTask> requestList)
    {
        _requestsList = requestList;
        _responseList = new List<TaskResponse>();
    }
    public List<TaskResponse> ParseAndExecute()
    {
        LoadAgentCommands();
        foreach (var cmd in _requestsList)
        {
            ExecuteCommand(cmd);
        }
        _requestsList.Clear();
        return _responseList;
    }

    private void ExecuteCommand(AgentTask task)
    {
        var command = _commands.FirstOrDefault(c => c.Name.Equals(task.Command, StringComparison.OrdinalIgnoreCase)); 
        if (command is null)
        {
            _responseList.Add(Responses.TaskResponse(task.Id, "Command not found"));
        }
        else
        {
            _responseList.Add(command.Execute(task));
        }
    }
    
    private static void LoadAgentCommands()
    {
        var self = Assembly.GetExecutingAssembly();

        foreach(var type in self.GetTypes())
        {
            if (type.IsSubclassOf(typeof(AgentCommand)))
            {
                var instance = (AgentCommand) Activator.CreateInstance(type);
                if (instance is not null)
                {
                    _commands.Add(instance);
                }
            }
        }
    }

    


}