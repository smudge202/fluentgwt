using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Xunit;
using Xunit.v3;

namespace FluentGwt;

[SuppressMessage("Performance", "CA1813", Justification = "Unsealed so a project can name its own integration attribute with the justification and reason fixed once.")]
[XunitTestCaseDiscoverer(typeof(IntegrationTheoryDiscoverer))]
public class IntegrationTheoryAttribute<Justifications> : TheoryAttribute, IFactAttribute
	where Justifications : struct, Enum
{
	private readonly string _gateMessage;

	public IntegrationTheoryAttribute(
		Justifications justification,
		string reason,
		[CallerFilePath] string? sourceFilePath = null,
		[CallerLineNumber] int sourceLineNumber = -1)
		: base(sourceFilePath, sourceLineNumber)
	{
		_gateMessage = IntegrationGate.SkipMessage(justification, reason);
		Justification = justification;
		Reason = reason;
	}

	public Justifications Justification { get; }

	public string Reason { get; }

	string? IFactAttribute.Skip => IntegrationGate.IsOpen ? Skip : _gateMessage;

	string? IFactAttribute.SkipUnless => IntegrationGate.IsOpen ? SkipUnless : null;

	string? IFactAttribute.SkipWhen => IntegrationGate.IsOpen ? SkipWhen : null;

	Type? IFactAttribute.SkipType => IntegrationGate.IsOpen ? SkipType : null;
}
