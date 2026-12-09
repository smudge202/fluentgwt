using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace FluentGwt;

[SuppressMessage("Performance", "CA1813", Justification = "Unsealed so a project can name its own integration attribute with the justification and reason fixed once.")]
public class IntegrationFactAttribute(
	IntegrationJustification justification,
	string reason,
	[CallerFilePath] string? sourceFilePath = null,
	[CallerLineNumber] int sourceLineNumber = -1)
	: IntegrationFactAttribute<IntegrationJustification>(justification, reason, sourceFilePath, sourceLineNumber);
