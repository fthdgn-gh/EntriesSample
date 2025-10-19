using System.CommandLine;

namespace EntriesSample.CLI.Commands.Extensions;

public static class CommandExtensions
{
    public static Argument<T> AddArgument<T>(this Command self, string name, string description)
    {
        var arg = new Argument<T>(name) { Description = description };
        self.Add(arg);
        return arg;
    }
    
    public static Command SetAction(this Command self, Action act)
    {
        self.SetAction(_ => act());
        return self;
    }
    
    public static Command SetAction(this Command self, Func<Task> act)
    {
        self.SetAction(async _ => await act());
        return self;
    }

    public static Command SetAction<TArg1>(this Command self, Argument<TArg1> arg1, Action<TArg1> act)
    {
        self.SetAction(result =>
        {
            var t1 = result.GetRequiredValue(arg1);
            act(t1);
        });
        return self;
    }
    
    public static Command SetAction<TArg1>(this Command self, Argument<TArg1> arg1, Func<TArg1, Task> act)
    {
        self.SetAction(async result =>
        {
            var t1 = result.GetRequiredValue(arg1);
            await act(t1);
        });
        return self;
    }
    
    public static Command SetAction<TArg1, TArg2>(this Command self, Argument<TArg1> arg1, Argument<TArg2> arg2, Action<TArg1, TArg2> act)
    {
        self.SetAction(result =>
        {
            var t1 = result.GetRequiredValue(arg1);
            var t2 = result.GetRequiredValue(arg2);
            act(t1, t2);
        });
        return self;
    }
    
    public static Command SetAction<TArg1, TArg2>(this Command self, Argument<TArg1> arg1, Argument<TArg2> arg2, Func<TArg1, TArg2, Task> act)
    {
        self.SetAction(async result =>
        {
            var t1 = result.GetRequiredValue(arg1);
            var t2 = result.GetRequiredValue(arg2);
            await act(t1, t2);
        });
        return self;
    }
    
    public static Command SetAction<TArg1, TArg2, TArg3>(this Command self, Argument<TArg1> arg1, Argument<TArg2> arg2, Argument<TArg3> arg3, Func<TArg1, TArg2, TArg3, Task> act)
    {
        self.SetAction(async result =>
        {
            var t1 = result.GetRequiredValue(arg1);
            var t2 = result.GetRequiredValue(arg2);
            var t3 = result.GetRequiredValue(arg3);
            await act(t1, t2, t3);
        });
        return self;
    }
}