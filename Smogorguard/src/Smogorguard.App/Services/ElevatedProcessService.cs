using System.Diagnostics;
using Smogorguard.Core.Models;

namespace Smogorguard.App.Services;

public sealed class ElevatedProcessService
{
    public OperationResult RunElevated(string fileName, string arguments)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas",
                WindowStyle = ProcessWindowStyle.Hidden
            });

            if (process is null)
            {
                return OperationResult.Failure("Could not start elevated process.");
            }

            process.WaitForExit();
            return process.ExitCode == 0
                ? OperationResult.Success("Elevated command completed.")
                : OperationResult.Failure($"Elevated command exited with code {process.ExitCode}.");
        }
        catch (Exception exception)
        {
            return OperationResult.Failure("Elevated command was cancelled or failed.", exception);
        }
    }
}
