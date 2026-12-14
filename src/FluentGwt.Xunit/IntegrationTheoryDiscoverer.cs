using System.Diagnostics.CodeAnalysis;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace FluentGwt;

[SuppressMessage("Performance", "CA1812", Justification = "Instantiated by xunit through the XunitTestCaseDiscoverer attribute on IntegrationTheoryAttribute")]
internal sealed class IntegrationTheoryDiscoverer : TheoryDiscoverer
{
	public override async ValueTask<IReadOnlyCollection<IXunitTestCase>> Discover(
		ITestFrameworkDiscoveryOptions discoveryOptions,
		IXunitTestMethod testMethod,
		IFactAttribute factAttribute)
	{
		if (IntegrationGate.IsOpen || factAttribute is not ITheoryAttribute gated)
			return await base.Discover(discoveryOptions, testMethod, factAttribute);
		var ungated = new UngatedTheory(gated);
		var testCases = await base.Discover(discoveryOptions, testMethod, ungated);
		return ungated.Discovered ? testCases : await base.CreateTestCasesForTheory(discoveryOptions, testMethod, gated);
	}

	protected override ValueTask<IReadOnlyCollection<IXunitTestCase>> CreateTestCasesForTheory(
		ITestFrameworkDiscoveryOptions discoveryOptions,
		IXunitTestMethod testMethod,
		ITheoryAttribute theoryAttribute)
	{
		if (theoryAttribute is not UngatedTheory ungated)
			return base.CreateTestCasesForTheory(discoveryOptions, testMethod, theoryAttribute);
		ungated.Discovered = true;
		return base.CreateTestCasesForTheory(discoveryOptions, testMethod, ungated.Gated);
	}

	protected override ValueTask<IReadOnlyCollection<IXunitTestCase>> CreateTestCasesForDataRow(
		ITestFrameworkDiscoveryOptions discoveryOptions,
		IXunitTestMethod testMethod,
		ITheoryAttribute theoryAttribute,
		ITheoryDataRow dataRow,
		object?[] testMethodArguments,
		string? baseDisplayName)
	{
		if (theoryAttribute is not UngatedTheory ungated)
			return base.CreateTestCasesForDataRow(discoveryOptions, testMethod, theoryAttribute, dataRow, testMethodArguments, baseDisplayName);
		ungated.Discovered = true;
		return base.CreateTestCasesForDataRow(discoveryOptions, testMethod, ungated.Gated, new GatedDataRow(dataRow, ungated.Gated.Skip), testMethodArguments, baseDisplayName);
	}
}
