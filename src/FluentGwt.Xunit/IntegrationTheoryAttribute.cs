using System.Runtime.CompilerServices;
using Xunit;
using Xunit.v3;

namespace FluentGwt;

public sealed class IntegrationTheoryAttribute : TheoryAttribute, IFactAttribute
{
	private readonly string _gateMessage;

	public IntegrationTheoryAttribute(
		IntegrationJustification justification,
		string reason,
		[CallerFilePath] string? sourceFilePath = null,
		[CallerLineNumber] int sourceLineNumber = -1)
		: base(sourceFilePath, sourceLineNumber)
	{
		_gateMessage = IntegrationGate.SkipMessage(justification, reason);
		Justification = justification;
		Reason = reason;
	}

	public IntegrationJustification Justification { get; }

	public string Reason { get; }

	string? IFactAttribute.Skip => IntegrationGate.IsOpen ? Skip : _gateMessage;

	string? IFactAttribute.SkipUnless => IntegrationGate.IsOpen ? SkipUnless : null;

	string? IFactAttribute.SkipWhen => IntegrationGate.IsOpen ? SkipWhen : null;

	Type? IFactAttribute.SkipType => IntegrationGate.IsOpen ? SkipType : null;
}
