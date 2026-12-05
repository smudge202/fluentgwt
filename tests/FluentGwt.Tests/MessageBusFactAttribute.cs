using System.Runtime.CompilerServices;

namespace FluentGwt.Tests;

internal sealed class MessageBusFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
	: IntegrationFactAttribute(IntegrationTests.Justification, IntegrationTests.Reason, sourceFilePath, sourceLineNumber);
