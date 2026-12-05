using System.Runtime.CompilerServices;

namespace FluentGwt.Tests;

internal sealed class MessageBusTheoryAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
	: IntegrationTheoryAttribute(IntegrationTests.Justification, IntegrationTests.Reason, sourceFilePath, sourceLineNumber);
