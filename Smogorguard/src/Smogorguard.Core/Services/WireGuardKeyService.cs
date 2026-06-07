using System.Diagnostics;
using Smogorguard.Core.Models;

namespace Smogorguard.Core.Services;

public sealed class WireGuardKeyService : IWireGuardKeyService
{
    private readonly string _wgPath;

    public WireGuardKeyService(string? wgPath = null)
    {
        _wgPath = string.IsNullOrWhiteSpace(wgPath) ? DependencyCheckerService.FindWireGuardCliExecutable() : wgPath;
    }

    public OperationResult<WireGuardKeyPair> GenerateKeyPair()
    {
        if (string.IsNullOrWhiteSpace(_wgPath) || !File.Exists(_wgPath))
        {
            return OperationResult<WireGuardKeyPair>.Failure("Official WireGuard tool wg.exe was not found. Install WireGuard for Windows to generate keys.");
        }

        var privateKeyResult = RunWg("genkey");

        if (privateKeyResult.IsFailure || string.IsNullOrWhiteSpace(privateKeyResult.Value))
        {
            return OperationResult<WireGuardKeyPair>.Failure(privateKeyResult.Message ?? "Could not generate WireGuard private key.", privateKeyResult.Exception);
        }

        var privateKey = privateKeyResult.Value.Trim();
        var publicKeyResult = RunWg("pubkey", privateKey);

        if (publicKeyResult.IsFailure || string.IsNullOrWhiteSpace(publicKeyResult.Value))
        {
            return OperationResult<WireGuardKeyPair>.Failure(publicKeyResult.Message ?? "Could not generate WireGuard public key.", publicKeyResult.Exception);
        }

        return OperationResult<WireGuardKeyPair>.Success(new WireGuardKeyPair(privateKey, publicKeyResult.Value.Trim()));
    }

    private OperationResult<string> RunWg(string arguments, string? standardInput = null)
    {
        try
        {
            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = _wgPath,
                Arguments = arguments,
                RedirectStandardInput = standardInput is not null,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            process.Start();

            if (standardInput is not null)
            {
                process.StandardInput.WriteLine(standardInput);
                process.StandardInput.Close();
            }

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            process.WaitForExit();

            return process.ExitCode == 0
                ? OperationResult<string>.Success(output)
                : OperationResult<string>.Failure(string.IsNullOrWhiteSpace(error) ? $"wg.exe {arguments} failed." : error.Trim());
        }
        catch (Exception exception)
        {
            return OperationResult<string>.Failure($"Could not run wg.exe {arguments}.", exception);
        }
    }
}
