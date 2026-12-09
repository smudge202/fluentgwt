namespace FluentGwt;

public abstract record State<Target>
{
	private readonly Transitions<Target> _transitions = new();

	protected abstract Func<Target> Subject { get; }

	internal Target Current => Subject();

	internal void AddTransition(Func<Target, Task> transition) =>
		_transitions.Add(transition);

	internal void DeferLast() =>
		_transitions.DeferLast();

	internal async Task<Target> Arrange()
	{
		var target = Subject();
		var fixture = target as ServiceFixture;
		var (immediate, deferred) = _transitions.Take();
		foreach (var transition in immediate)
		{
			fixture?.BeginStep();
			await transition(target);
		}
		if (fixture is not null)
		{
			fixture.BeginStep();
			await fixture.StartHosts();
		}
		foreach (var transition in deferred)
		{
			fixture?.BeginStep();
			await transition(target);
		}
		if (fixture is not null)
		{
			fixture.ChooseSeedNow();
			fixture.BeginStep();
			await fixture.StartHostedServices();
			fixture.BeginStep();
		}
		return target;
	}
}
