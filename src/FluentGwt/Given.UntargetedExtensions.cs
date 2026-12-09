namespace FluentGwt;

public static class UntargetedGivenExtensions
{
	[Obsolete(FluentGwt.Given.UntargetedChainsAreRemoved)]
	public static Given Given(this Given given, Action transition) =>
		given.Given(transition.AsCompletedTask);

	[Obsolete(FluentGwt.Given.UntargetedChainsAreRemoved)]
	public static Given Given(this Given given, Func<Task> transition)
	{
		ArgumentNullException.ThrowIfNull(given);
		given.AddTransition(_ => transition());
		return given;
	}
}
