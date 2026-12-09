namespace FluentGwt;

public static class StateHolderExtensions
{
	private const string ChainStateIsRemoved = "Chain state is removed in 2.0; read the value from the fixture instead - see README";

	[Obsolete(ChainStateIsRemoved)]
	public static Value Get<Value>(this StateHolder state)
	{
		ArgumentNullException.ThrowIfNull(state);
		return state.GetState<Value>(StateHolder.DefaultKey);
	}

	[Obsolete(ChainStateIsRemoved)]
	public static Value Get<Value>(this StateHolder state, string name)
	{
		ArgumentNullException.ThrowIfNull(state);
		return state.GetState<Value>(name);
	}

	[Obsolete(ChainStateIsRemoved)]
	public static Value Get<Value>(this StateHolder state, object key)
	{
		ArgumentNullException.ThrowIfNull(state);
		return state.GetState<Value>(key);
	}
}
