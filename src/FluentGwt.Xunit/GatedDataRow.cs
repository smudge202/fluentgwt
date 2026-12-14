using Xunit;

namespace FluentGwt;

internal sealed class GatedDataRow(ITheoryDataRow row, string? gateMessage) : ITheoryDataRow
{
	public bool? DisableParallelization => row.DisableParallelization;

	public bool? Explicit => row.Explicit;

	public string? Label => row.Label;

	public string? Skip => gateMessage;

	public Type? SkipType => null;

	public string? SkipUnless => null;

	public string? SkipWhen => null;

	public string? TestDisplayName => row.TestDisplayName;

	public int? Timeout => row.Timeout;

	public Dictionary<string, HashSet<string>>? Traits => row.Traits;

	public object?[] GetData() => row.GetData();
}
