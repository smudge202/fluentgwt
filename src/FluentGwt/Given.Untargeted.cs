namespace FluentGwt;

public sealed record Given : GivenBase<Given>
{
	internal const string UntargetedChainsAreRemoved = "Untargeted chains are removed in 2.0; start the chain from a fixture instead - see README";
	private const string ChainStateIsRemoved = "Chain state is removed in 2.0; keep the value on the fixture instead - see README";

	protected override Func<Given> Subject =>
		() => this;

	[Obsolete(UntargetedChainsAreRemoved)]
	public Given() { }

	[Obsolete(ChainStateIsRemoved)]
	public static GivenBase<Given> With<Value>(Value state) =>
		new Given().Given(state);

	[Obsolete(ChainStateIsRemoved)]
	public static GivenBase<Given> With<Value>(string name, Value state) =>
		new Given().Given(name, state);

	[Obsolete(ChainStateIsRemoved)]
	public static GivenBase<Given> With<Value>(object key, Value state) =>
		new Given().Given(key, state);

	[Obsolete(UntargetedChainsAreRemoved)]
	public static Given With(Action transition) =>
		new Given().Given(transition);

	[Obsolete(UntargetedChainsAreRemoved)]
	public static Given With(Func<Task> transition) =>
		new Given().Given(transition);
}
