using System.Runtime.CompilerServices;

namespace FluentGwt;

public static class GivenExtensions
{
	private const string ChainStateIsRemoved = "Chain state is removed in 2.0; keep the value on the fixture instead - see README";
	private const string RowStateIsRemoved = "Chain state is removed in 2.0; use Given(row, (x, value) => ...) to put the row's value on the fixture - see README";

	public static Given<Target> Given<Target>(this Target target) =>
		new(target);

	[Obsolete(ChainStateIsRemoved)]
	[OverloadResolutionPriority(-4)]
	public static Given<Target> Given<Target, Value>(this Target target, Value state)
	{
		if (typeof(Target) == typeof(Value))
			throw new InvalidOperationException(
				$"The target of the Given cannot be replaced by adding another default {typeof(Target)} - consider using a named or keyed instance");
		return target.Given(StateHolder.DefaultKey, state);
	}

	[Obsolete(ChainStateIsRemoved)]
	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Value>(this Target target, string name, Value state) =>
		target.Given((object)name, state);

	[Obsolete(ChainStateIsRemoved)]
	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Value>(this Target target, object key, Value state)
	{
		var given = target.Given();
		given.AddState(key, () => state);
		return given;
	}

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

	[Obsolete(ChainStateIsRemoved)]
	[OverloadResolutionPriority(-2)]
	public static GivenBase<Target> Given<Target, Value>(this GivenBase<Target> given, Value state) =>
		given.Given(StateHolder.DefaultKey, state);

	[Obsolete(ChainStateIsRemoved)]
	public static GivenBase<Target> Given<Target, Value>(this GivenBase<Target> given, string name, Value state) =>
		given.Given((object)name, state);

	[Obsolete(ChainStateIsRemoved)]
	public static GivenBase<Target> Given<Target, Value>(this GivenBase<Target> given, object key, Value state)
	{
		ArgumentNullException.ThrowIfNull(given);
		given.AddState(key, () => state);
		return given;
	}

	[Obsolete(ChainStateIsRemoved)]
	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Value>(this Given<Target> given, Value state)
	{
		if (typeof(Target) == typeof(Value))
			throw new InvalidOperationException(
				$"The target of the Given cannot be replaced by adding another default {typeof(Target)} - consider using a named or keyed instance");
		return given.Given(StateHolder.DefaultKey, state);
	}

	[Obsolete(ChainStateIsRemoved)]
	public static Given<Target> Given<Target, Value>(this Given<Target> given, string name, Value state) =>
		given.Given((object)name, state);

	[Obsolete(ChainStateIsRemoved)]
	public static Given<Target> Given<Target, Value>(this Given<Target> given, object key, Value state)
	{
		ArgumentNullException.ThrowIfNull(given);
		given.AddState(key, () => state);
		return given;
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

	[Obsolete(RowStateIsRemoved)]
	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row) =>
		target.Given().Given(row);

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Action<Target, Value> apply) =>
		target.Given().Given(row, apply);

	[OverloadResolutionPriority(-1)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Func<Target, Value, Task> apply) =>
		target.Given().Given(row, apply);

	[OverloadResolutionPriority(-2)]
	public static Given<Target> Given<Target, Value>(this Target target, FixtureRow<Value> row, Func<Target, Value, ValueTask> apply) =>
		target.Given().Given(row, apply);

	[Obsolete(RowStateIsRemoved)]
	public static Given<Target> Given<Target, Value>(this Given<Target> given, FixtureRow<Value> row)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(row);
		return given.Given(x =>
		{
			var value = row.Evaluate(x);
			given.AddState(StateHolder.DefaultKey, () => value);
		});
	}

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
