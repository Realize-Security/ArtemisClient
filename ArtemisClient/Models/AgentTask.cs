using System.Runtime.Serialization;

namespace ArtemisClient.Models;

[DataContract]
public class AgentTask : CmdRequestName
{
    [DataMember(Name = "id")]
    public string Id { get; set; }
    
    [DataMember(Name = "command")]
    public override string Command { get; set; }
    
    [DataMember(Name = "arguments")]
    public string[] Arguments { get; set; }
    
    [DataMember(Name = "file_name")]
    public string FileName { get; set; }

    [DataMember(Name = "file_bytes")]
    public byte[] FileBytes
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FileName)) return new byte[0];
            return Convert.FromBase64String(FileName);
        }
    }
    

}

public abstract class CmdRequestName
{
    public abstract string Command { get; set; }
}