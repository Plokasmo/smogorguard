using System.Diagnostics;

namespace Smogorguard.Core.Services;

public sealed class WireGuardStatusService : IWireGuardStatusService
{
    public string GetStatusSummary()
    {
        var wgPath = DependencyCheckerService.FindWireGuardCliExecutable();

        if (string.IsNullOrWhiteSpace(wgPath) || !File.Exists(wgPath))
        {
            return "WireGuard status unavailable because wg.exe was not found.";
        }

        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = wgPath,
                Arguments = "show",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.Start();
            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                return string.IsNullOrWhiteSpace(error)
                    ? "WireGuard status unavailable."
                    : $"WireGuard status unavailable: {error.Trim()}";
            }

            return string.IsNullOrWhiteSpace(output)
                ? "No active WireGuard tunnel reported by wg.exe."
                : output.Trim();
        }
        catch (Exception exception)
        {
            return $"WireGuard status check failed: {exception.Message}";
        }
    }
}
