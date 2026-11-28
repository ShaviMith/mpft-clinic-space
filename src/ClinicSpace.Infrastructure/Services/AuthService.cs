using ClinicSpace.Core.Entities;
using ClinicSpace.Core.Interfaces;
using ClinicSpace.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ClinicSpace.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ClinicSpaceDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AuthService(ClinicSpaceDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<User?> ValidateCredentialsAsync(string email, string password)
    {
        var normalisedEmail = email.Trim().ToLowerInvariant();

        var user = await _db.Users
            .SingleOrDefaultAsync(u => u.Email == normalisedEmail && u.IsActive);

        if (user is null)
            return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
            return null;

        // If the hashing algorithm has been strengthened since this hash was made, upgrade it
        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _hasher.HashPassword(user, password);
            await _db.SaveChangesAsync();
        }

        return user;
    }
}