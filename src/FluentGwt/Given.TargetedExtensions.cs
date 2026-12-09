using System.Runtime.CompilerServices;

namespace FluentGwt;

public static class GivenExtensions
{
	public static Given<Target> Given<Target>(this Target target) =>
		new(target);

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target>(this Target target, Action<Target> transition) =>
		new(target, transition.AsCompletedTask());

	[OverloadResolutionPriority(-3)]
	public static Given<Target> Given<Target, Result>(this Target target, Func<Target, Result> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x =>
		{
			transition(x);
			return Task.CompletedTask;
		});
	}

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target>(this Target target, Func<Target, Task> transition) =>
		new(target, transition);

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Result>(this Target target, Func<Target, Task<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x));
	}

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target>(this Target target, Func<Target, ValueTask> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x).AsTask());
	}

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Result>(this Target target, Func<Target, ValueTask<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x).AsTask());
	}

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target>(this Target target, Func<Target, CancellationToken, Task> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x, Runner.Token));
	}

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Result>(this Target target, Func<Target, CancellationToken, Task<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x, Runner.Token));
	}

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target>(this Target target, Func<Target, CancellationToken, ValueTask> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x, Runner.Token).AsTask());
	}

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Result>(this Target target, Func<Target, CancellationToken, ValueTask<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return new(target, x => transition(x, Runner.Token).AsTask());
	}

	public static Given<Target> Given<Target>(this Given<Target> given, Action<Target> transition) =>
		given.Given(transition.AsCompletedTask());

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Result>(this Given<Target> given, Func<Target, Result> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(transition);
		given.AddTransition(x =>
		{
			transition(x);
			return Task.CompletedTask;
		});
		return given;
	}

	[OverloadResolutionPriority(1)]
	public static Given<Target> Given<Target>(this Given<Target> given, Func<Target, Task> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		given.AddTransition(transition);
		return given;
	}

	[OverloadResolutionPriority(1)]
	public static Given<Target> Given<Target, Result>(this Given<Target> given, Func<Target, Task<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(transition);
		given.AddTransition(x => transition(x));
		return given;
	}

	public static Given<Target> Given<Target>(this Given<Target> given, Func<Target, ValueTask> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return given.Given(x => transition(x).AsTask());
	}

	public static Given<Target> Given<Target, Result>(this Given<Target> given, Func<Target, ValueTask<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(transition);
		given.AddTransition(x => transition(x).AsTask());
		return given;
	}

	[OverloadResolutionPriority(1)]
	public static Given<Target> Given<Target>(this Given<Target> given, Func<Target, CancellationToken, Task> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return given.Given(x => transition(x, Runner.Token));
	}

	[OverloadResolutionPriority(1)]
	public static Given<Target> Given<Target, Result>(this Given<Target> given, Func<Target, CancellationToken, Task<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(transition);
		given.AddTransition(x => transition(x, Runner.Token));
		return given;
	}

	public static Given<Target> Given<Target>(this Given<Target> given, Func<Target, CancellationToken, ValueTask> transition)
	{
		ArgumentNullException.ThrowIfNull(transition);
		return given.Given(x => transition(x, Runner.Token).AsTask());
	}

	public static Given<Target> Given<Target, Result>(this Given<Target> given, Func<Target, CancellationToken, ValueTask<Result>> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(transition);
		given.AddTransition(x => transition(x, Runner.Token).AsTask());
		return given;
	}

	public static Given<Target> And<Target>(this Given<Target> given, Action<Target> transition) => given.Given(transition);

	[OverloadResolutionPriority(-1)]
	public static Given<Target> And<Target, Result>(this Given<Target> given, Func<Target, Result> transition) => given.Given(transition);

	[OverloadResolutionPriority(1)]
	public static Given<Target> And<Target>(this Given<Target> given, Func<Target, CancellationToken, Task> transition) => given.Given(transition);

	[OverloadResolutionPriority(1)]
	public static Given<Target> And<Target, Result>(this Given<Target> given, Func<Target, CancellationToken, Task<Result>> transition) => given.Given(transition);

	public static Given<Target> And<Target>(this Given<Target> given, Func<Target, CancellationToken, ValueTask> transition) => given.Given(transition);

	public static Given<Target> And<Target, Result>(this Given<Target> given, Func<Target, CancellationToken, ValueTask<Result>> transition) => given.Given(transition);

	[OverloadResolutionPriority(1)]
	public static Given<Target> And<Target>(this Given<Target> given, Func<Target, Task> transition) => given.Given(transition);

	[OverloadResolutionPriority(1)]
	public static Given<Target> And<Target, Result>(this Given<Target> given, Func<Target, Task<Result>> transition) => given.Given(transition);

	public static Given<Target> And<Target>(this Given<Target> given, Func<Target, ValueTask> transition) => given.Given(transition);

	public static Given<Target> And<Target, Result>(this Given<Target> given, Func<Target, ValueTask<Result>> transition) => given.Given(transition);

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Action<Target, Value> apply) =>
		target.Given().Given(row, apply);

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Func<Target, Value, Task> apply) =>
		target.Given().Given(row, apply);

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Func<Target, Value, ValueTask> apply) =>
		target.Given().Given(row, apply);

	public static Given<Target> Given<Target, Value>(this Given<Target> given, FixtureRow<Value> row, Action<Target, Value> apply)
	{
		ArgumentNullException.ThrowIfNull(row);
		ArgumentNullException.ThrowIfNull(apply);
		return given.Given(x => apply(x, row.Evaluate(x)));
	}

	[OverloadResolutionPriority(1)]
	public static Given<Target> Given<Target, Value>(this Given<Target> given, FixtureRow<Value> row, Func<Target, Value, Task> apply)
	{
		ArgumentNullException.ThrowIfNull(row);
		ArgumentNullException.ThrowIfNull(apply);
		return given.Given(x => apply(x, row.Evaluate(x)));
	}

	public static Given<Target> Given<Target, Value>(this Given<Target> given, FixtureRow<Value> row, Func<Target, Value, ValueTask> apply)
	{
		ArgumentNullException.ThrowIfNull(row);
		ArgumentNullException.ThrowIfNull(apply);
		return given.Given(x => apply(x, row.Evaluate(x)));
	}
}
