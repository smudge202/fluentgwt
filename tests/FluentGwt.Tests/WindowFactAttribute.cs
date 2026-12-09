using System.Runtime.CompilerServices;

namespace FluentGwt.Tests;

internal sealed class WindowFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
	: IntegrationFactAttribute<RenderingJustification>(IntegrationTests.Rendering, IntegrationTests.RenderingReason, sourceFilePath, sourceLineNumber);
