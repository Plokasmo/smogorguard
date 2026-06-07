using System.IO;
using Smogorguard.Core.Models;

namespace Smogorguard.App.Services;

public sealed class LogReader
{
    public string LogFilePath { get; } = LogFileLocator.GetLogFilePath();

    public OperationResult<string> Read()
    {
        try
        {
            if (!File.Exists(LogFilePath))
            {
                return OperationResult<string>.Success("No app log file exists yet.");
            }

            using var stream = new FileStream(LogFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(stream);
            return OperationResult<string>.Success(reader.ReadToEnd());
        }
        catch (Exception exception)
        {
            return OperationResult<string>.Failure("Could not read the app log file.", exception);
        }
    }
}
