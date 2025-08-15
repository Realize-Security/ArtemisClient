using System.ComponentModel;

namespace ArtemisClient.Config;

public class AgentConfig 
{
    public int Sleep { get; set; }
    public int UtcOffset { get; set; }
    public int SleepSeconds { get; set; }
    public int Cipher { get; set; }

    public AgentConfig()
    {
        this.Sleep = 30; // Seconds
        this.UtcOffset = 8; // Hours
        this.SleepSeconds = Sleep * 1000;
    }
    
}