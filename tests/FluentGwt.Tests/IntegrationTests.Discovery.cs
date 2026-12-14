using System.Reflection;
using AwesomeAssertions;
using Xunit;
using Xunit.Sdk;
using Xunit.v3;

namespace FluentGwt.Tests;

public sealed partial class IntegrationTests
{
#if !INTEGRATION
	[Fact]
	public Task WhenMarkerIsAbsentThenEveryIntegrationTheoryRowIsSkippedWithTheMessage()
		=> nameof(DiscoverySamples.Rows)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(GateMessage, GateMessage));

	[Fact]
	public Task WhenMarkerIsAbsentThenAnIntegrationTheoryRowIgnoresItsOwnSkipCondition()
		=> nameof(DiscoverySamples.RowsWithTheirOwnSkip)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(GateMessage, GateMessage));

	[Fact]
	public Task WhenMarkerIsAbsentThenEveryConsumerJustifiedTheoryRowIsSkippedNamingTheConsumerFlags()
		=> nameof(DiscoverySamples.ConsumerJustifiedRows)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(RenderingGateMessage, RenderingGateMessage));

	[Fact]
	public Task WhenMarkerIsAbsentAndTheoryDataNeedsIntegrationThenTheTheoryIsSkippedAsOne()
		=> nameof(DiscoverySamples.RowsThatNeedIntegration)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(GateMessage));

	[Fact]
	public Task WhenMarkerIsAbsentAndTheoryHasNoDataThenTheTheoryIsSkippedAsOne()
		=> nameof(DiscoverySamples.NoRows)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(GateMessage));

	[Fact]
	public Task WhenMarkerIsAbsentAndTheoryDataIsNotEnumeratedAtDiscoveryThenTheTheoryIsSkippedAsOne()
		=> nameof(DiscoverySamples.RowsNotEnumeratedAtDiscovery)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(GateMessage));
#else
	[Fact]
	public Task WhenMarkerIsPresentThenEveryIntegrationTheoryRowIsDiscoveredToRun()
		=> nameof(DiscoverySamples.Rows)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(null, null));

	[Fact]
	public Task WhenMarkerIsPresentThenAnIntegrationTheoryRowAppliesItsOwnSkipCondition()
		=> nameof(DiscoverySamples.RowsWithTheirOwnSkip)
			.Given()
			.When(x => SkipReasonsOfEachDiscoveredRow(x))
			.Then(reasons => reasons.Should().Equal(null, OwnSkip));
#endif

	private static async Task<IReadOnlyList<string?>> SkipReasonsOfEachDiscoveredRow(string methodName)
	{
		var method = typeof(DiscoverySamples).GetMethod(methodName) ?? throw new InvalidOperationException($"{methodName} is not a discovery sample.");
		var attribute = method.GetCustomAttributes().OfType<IFactAttribute>().Single();
		var declared = attribute.GetType().GetCustomAttribute<XunitTestCaseDiscovererAttribute>() ?? throw new InvalidOperationException($"{attribute.GetType()} names no discoverer.");
		var discoverer = (IXunitTestCaseDiscoverer)Activator.CreateInstance(declared.Type)!;
		var collection = new XunitTestCollection(new XunitTestAssembly(method.Module.Assembly, configFilePath: null), null, false, nameof(DiscoverySamples));
		var testMethod = new XunitTestMethod(new XunitTestClass(typeof(DiscoverySamples), collection), method, []);
		var options = new DiscoveryOptions();
		options.SetPreEnumerateTheories(true);
		var testCases = await discoverer.Discover(options, testMethod, attribute);
		return [.. testCases.OrderBy(testCase => testCase.TestCaseDisplayName, StringComparer.Ordinal).Select(testCase => testCase.SkipReason)];
	}

	public abstract class DiscoverySamples
	{
		public static IEnumerable<TheoryDataRow<int>> Unconditional() => [new(1), new(2) { Skip = OwnSkip, SkipUnless = nameof(Applies), SkipType = typeof(IntegrationTests) }];

		public static IEnumerable<TheoryDataRow<int>> Empty() => [];

		[MessageBusTheory]
		[InlineData(1)]
		[InlineData(2)]
		public static void Rows(int row) => Assert.True(row > 0);

		[MessageBusTheory]
		[MemberData(nameof(Unconditional))]
		public static void RowsWithTheirOwnSkip(int row) => Assert.True(row > 0);

		[IntegrationTheory<RenderingJustification>(Rendering, RenderingReason)]
		[InlineData(1)]
		[InlineData(2)]
		public static void ConsumerJustifiedRows(int row) => Assert.True(row > 0);

		[MessageBusTheory]
		[MemberData(nameof(RowsNeedingIntegration), MemberType = typeof(IntegrationTests))]
		public static void RowsThatNeedIntegration(int row) => Assert.True(row > 0);

		[MessageBusTheory]
		[MemberData(nameof(Empty))]
		public static void NoRows(int row) => Assert.True(row > 0);

		[MessageBusTheory(DisableDiscoveryEnumeration = true)]
		[InlineData(1)]
		[InlineData(2)]
		public static void RowsNotEnumeratedAtDiscovery(int row) => Assert.True(row > 0);
	}

	private sealed class DiscoveryOptions : ITestFrameworkDiscoveryOptions
	{
		private readonly Dictionary<string, object?> _values = [];

		public TValue? GetValue<TValue>(string name) => _values.TryGetValue(name, out var value) ? (TValue?)value : default;

		public void SetValue<TValue>(string name, TValue value) => _values[name] = value;

		public string ToJson() => "{}";
	}
}
