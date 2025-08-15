using System.IO.Compression;
using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Unzip : AgentCommand
{
    public override string Name => "unzip";

    public override TaskResponse Execute(AgentTask task)
    {
        string result;
        try
        {
            var pathIn = task.Arguments[0];
            var pathOut = task.Arguments[1];
            if (pathIn is null)
            {
                result = "Error: infile required";
            }
            else
            {
                if (pathOut is null)
                    pathOut = @"C:\temp";
                
                ZipFile.ExtractToDirectory(pathIn, pathOut);
                result = "Zip created: " + pathOut;
            }
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }
        return Responses.TaskResponse(task.Id, result);
    }
}