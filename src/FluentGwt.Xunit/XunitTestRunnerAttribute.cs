using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace FluentGwt;

[AttributeUsage(AttributeTargets.Assembly)]
public sealed class XunitTestRunnerAttribute : TestRunnerAttribute
{
	public override CancellationToken CancellationToken => TestContext.Current.CancellationToken;

	public override string? TestIdentity => TestContext.Current.Test switch
	{
		IXunitTest test => Identity(test),
		{ } test => test.TestDisplayName,
		null => null,
	};

	public override Action<string>? Output => TestContext.Current.TestOutputHelper is { } output ? output.WriteLine : null;

	private static string Identity(IXunitTest test)
	{
		var name = $"{test.TestMethod.TestClass.TestClassName}.{test.TestMethod.MethodName}";
		var arguments = test.TestMethodArguments;
		if (arguments.Length == 0)
			return name;
		var method = test.TestMethod.Method;
		var generics = method.IsGenericMethodDefinition ? method.ResolveGenericTypes(arguments) : null;
		return method.GetDisplayNameWithArguments(name, arguments, generics);
	}
}
