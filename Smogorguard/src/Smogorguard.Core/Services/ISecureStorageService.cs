namespace Smogorguard.Core.Services;

public interface ISecureStorageService
{
    string Protect(string plainText);

    string Unprotect(string protectedText);
}
