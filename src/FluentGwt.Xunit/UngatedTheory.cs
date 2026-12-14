using Xunit.v3;

namespace FluentGwt;

internal sealed class UngatedTheory(ITheoryAttribute gated) : ITheoryAttribute
{
	public ITheoryAttribute Gated => gated;

	public bool Discovered { get; set; }

	public bool DisableDiscoveryEnumeration => gated.DisableDiscoveryEnumeration;

	public bool IncludeTestCaseIndex => gated.IncludeTestCaseIndex;

	public bool SkipTestWithoutData => gated.SkipTestWithoutData;

	public bool DisableParallelization => gated.DisableParallelization;

	public string? DisplayName => gated.DisplayName;

	public bool Explicit => gated.Explicit;

	public string? Skip => null;

	public Type[]? SkipExceptions => gated.SkipExceptions;

	public Type? SkipType => null;

	public string? SkipUnless => null;

	public string? SkipWhen => null;

	public string? SourceFilePath => gated.SourceFilePath;

	public int? SourceLineNumber => gated.SourceLineNumber;

	public int Timeout => gated.Timeout;
}
