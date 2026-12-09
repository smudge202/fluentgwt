namespace FluentGwt;

public sealed record Given<Target> : GivenBase<Target>
{
	private readonly Target _target;

	protected override Func<Target> Subject =>
		() => _target;

	internal Given(Target target) =>
		_target = target;

	internal Given(Target target, Func<Target, Task> transition)
		: this(target) => AddTransition(transition);

	public Given<Target> Deferred()
	{
		DeferLast();
		return this;
	}
}
