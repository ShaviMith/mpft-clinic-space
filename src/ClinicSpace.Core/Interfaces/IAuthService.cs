using ClinicSpace.Core.Entities;

namespace ClinicSpace.Core.Interfaces;

public interface IAuthService
{
    /// Returns the user if the email and password are correct and the account is active; otherwise null.
    Task<User?> ValidateCredentialsAsync(string email, string password);
}