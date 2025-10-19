using EntriesSample.Context;
using EntriesSample.Core.Models;
using EntriesSample.Core.Utilities;

namespace EntriesSample.Services;

public class ContextService : IContextService
{
    public ContextService(EntriesDb context, SessionManager<UserSession> sessionManager)
    {
        Context = context;
        var session = sessionManager.LoadSession();
        Context.CurrentUser = session;
    }
    public EntriesDb Context { get; }
}