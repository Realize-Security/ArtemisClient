# ArtemisClient

ArtemisClient is a `.NET 6.0` C# malware implant targeting Windows hosts and designed to work alongside JanusC2 and integrated with the API which JanusC2 exposed (`ArtemisClient/API`). This was a test project from several years ago and whilst it works, is extremely rudimentary. It was initially based off a C# project shown in a Zero Point Security's (discontinued) 'C2 Development' course and was extended as part of Realize Security's internal red teaming R&D. 

The client was originally deployed using variations of HID attacks (Arduino, USB Rubber Ducky, OMG Cable etc) which persisted the self-contained binary to the victim user's home folder and executed it. 

The agent itself then communicated with the JanusC2 server and allowed a remote attacker to enumerate and interact with the file system, compress and transfer files (upload and download), and execute commands.

All command functions (`ArtemisClient/Commands`) were exposed internally as modules with string identifiers. The Agent primarily relied on the .NET Core Windows API rather than running shell commands, to limit detecatbaility, an example is shown below for the `whoami` command.

```csharp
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
```

These commands ran as tasks (`ArtemisClient/Models/AgentTask.cs`) and results (`ArtemisClient/Models/TaskResponse.cs`) were returned via the API to the JanusC2 server.

Whilst rudimentary, the agent was fairly effective, and, typically, was only detected when obviously malicious code such as process injection and shellcode execution was used.

Worth noting, this was only ever intended for and used for training and testing, it was never deployed in any operational capacity. 