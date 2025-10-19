using EntriesSample.Context;
using EntriesSample.Core.Models;
using EntriesSample.Core.Utilities;
using EntriesSample.Entities;
using EntriesSample.Services.Abstractions;
using LanguageExt;
using LanguageExt.Common;
using Microsoft.EntityFrameworkCore;

namespace EntriesSample.Services;

public class UsersService : IUsersService
{
    private readonly SessionManager<UserSession> _sessionManager;
    private readonly EntriesDb _context;

    public UsersService(
        IContextService contextService,
        SessionManager<UserSession>  sessionManager)
    {
        _sessionManager = sessionManager;
        _context = contextService.Context;
    }

    public async Task<Either<User, Error>> GetCurrentUserAsync()
    {
        if (!_sessionManager.IsSessionValid())
            return Error.New("You must be logged in to get the current profile.");
        var session = _sessionManager.LoadSession();
        if(session is null)
            return Error.New("You must be logged in to get the current profile.");
        return await GetUserAsync(session.Id);
    }

    public async Task<Either<User, Error>> GetUserAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if(user is null)
            return Error.New("User not found");
        return user;
    }

    public async Task<Either<User, Error>> RegisterAsync(string handle, string password)
    {
        if(await _context.Users.AnyAsync(x => x.Handle == handle))
            return Error.New("User already exists");
        
        var user = new User { Handle = handle };
        var (hash, salt) = PasswordHasher.HashPassword(password);
        user.Hash = hash;
        user.Salt = salt;
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<Either<User, Error>> LoginAsync(string handle, string password)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Handle == handle);
        if(user is null)
            return Error.New("Handle or password is wrong. Please verify your credentials.");
        var isVerified = PasswordHasher.VerifyPassword(password, user.Hash, user.Salt);
        if(!isVerified)
            return Error.New("Handle or password is wrong. Please verify your credentials.");
        _sessionManager.SaveSession(new () { Id = user.Id });
        return user;
    }

    public async Task<Either<Unit, Error>> LogoutAsync()
    {
        if (!_sessionManager.IsSessionValid())
            return Error.New("You need to be logged in to logout.");
        
        _sessionManager.ClearSession();
        return Unit.Default;
    }
}