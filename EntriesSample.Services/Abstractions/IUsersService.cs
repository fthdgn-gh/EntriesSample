using EntriesSample.Entities;
using LanguageExt;
using LanguageExt.Common;

namespace EntriesSample.Services.Abstractions;

public interface IUsersService
{
    public Task<Either<User, Error>> GetCurrentUserAsync();
    public Task<Either<User, Error>> GetUserAsync(Guid id);
    public Task<Either<User, Error>> RegisterAsync(string handle, string password);
    public Task<Either<User, Error>> LoginAsync(string handle, string password);
    public Task<Either<Unit, Error>> LogoutAsync();
}