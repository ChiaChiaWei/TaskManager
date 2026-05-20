namespace TaskManager.Core.Interfaces;

public interface IAuthService
{
    string GenerateToken(string username);
    bool ValidateCredentials(string username, string password);
}
