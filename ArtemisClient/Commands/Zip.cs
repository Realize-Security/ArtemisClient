using System.IO.Compression;
using ArtemisClient.Common;
using ArtemisClient.Models;

namespace ArtemisClient.Commands;

public class Zip : AgentCommand
{
    public override string Name => "zip";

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
                {
                    pathOut = "C:\\temp";
                }
                
                var filename = pathIn.Split("\\").Last();
                
                var attr = File.GetAttributes(pathIn);
                if (!Utils.IsFile(pathIn))
                {
                    Utils.ZipDir(pathIn, pathOut);
                    result = "Zip created: " + pathOut + "\\" + filename;
                }
                else
                {
                    var tmp = Directory.CreateDirectory("C:\\Temp\\temp_dir");
                    File.Move(pathIn,  $@"{tmp.FullName}\{pathIn.Split("\\").Last()}" );
                    Utils.ZipDir(tmp.FullName, pathOut);
                    Directory.Delete(tmp.FullName, true);
                    result = "Zip created: " + pathOut ;
                }
            }
        }
        catch (Exception e)
        {
            result = "Exception: " + e.StackTrace;
        }
        return Common.Responses.TaskResponse(task.Id, result);
    }
    
}