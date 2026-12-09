using System.Reflection;
using Xunit;
using Xunit.v3;

namespace FluentGwt;

public static class IntegrationGate
{
	public static bool IsOpen => TestAssembly()?.IsDefined(typeof(IntegrationEnabledAttribute), inherit: false) ?? false;

	private static Assembly? TestAssembly() =>
		TestContext.Current.TestAssembly is IXunitTestAssembly assembly
			? assembly.Assembly
			: Assembly.GetEntryAssembly();

	internal static string SkipMessage<Justifications>(Justifications justification, string reason)
		where Justifications : struct, Enum
	{
		if (EqualityComparer<Justifications>.Default.Equals(justification, default))
			throw new ArgumentException("An integration test must declare its justification: what makes it one.", nameof(justification));
		if (string.IsNullOrWhiteSpace(reason))
			throw new ArgumentException("An integration test must give a reason: why, in the author's words.", nameof(reason));
		return $"Integration disabled (built without FluentGwtIntegration=true). Justification: {justification}. Reason: {reason}";
	}
}
