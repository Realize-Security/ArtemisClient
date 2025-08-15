using ArtemisClient.Config;
using static ArtemisClient.API.ApiClient;


namespace ArtemisClient;

class Artemis
{
    public static AgentConfig Config = new();

    static async Task Main()
    {
        while (!LicenseCheck().Result)
        {
            Thread.Sleep(Config.SleepSeconds);
        }
        await CommandLoop();
    }

    private static async Task CommandLoop()
    {
        while (true)
        {
            var commands = await GetCommands();
            if (commands is {Count: > 0})
            {
                var cmd = new Commands.Commands(commands);
                var resultsList = cmd.ParseAndExecute();
                if (resultsList.Count > 0)
                {
                    await SendResponse(resultsList);
                }
            }
            Thread.Sleep(Config.SleepSeconds);
        }
    }
}