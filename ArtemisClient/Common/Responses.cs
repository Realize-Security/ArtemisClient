using ArtemisClient.Models;

namespace ArtemisClient.Common;

public static class Responses
{
    public static TaskResponse TaskResponse(string id, string result)
    {
        return new TaskResponse
        {
            Id = id,
            Result = Utils.EncodeCommand(result)
        };
    }
}