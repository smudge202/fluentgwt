using System.Runtime.CompilerServices;
using AwesomeAssertions;
using Xunit;
using Xunit.v3;

namespace FluentGwt.Tests;

public sealed partial class IntegrationTests
{
	internal const IntegrationJustification Justification = IntegrationJustification.NetworkIo | IntegrationJustification.MultipleThreads;
	internal const string Reason = "Publishes to the real message bus";
#if !INTEGRATION
	private const string GateMessage = "Integration disabled (built without FluentGwtIntegration=true). Justification: NetworkIo, MultipleThreads. Reason: Publishes to the real message bus";
#endif
	private const string OwnSkip = "Applies only where the condition holds";

	public static bool Applies => true;

	public static IEnumerable<TheoryDataRow<int>> RowsNeedingIntegration()
	{
		if (!IntegrationGate.IsOpen)
			throw new InvalidOperationException("Theory data was enumerated while the integration gate was closed.");
		yield return new(1);
		yield return new(2);
	}

	[Fact]
	public Task WhenIntegrationFactHasNoJustificationThenItIsRefused()
		=> Reason
			.Given()
			.When(_ => new IntegrationFactAttribute(default, Reason))
			.ThenThrows<ArgumentException>(e => e.Message.Should().Contain("justification"));

	[Fact]
	public Task WhenIntegrationFactHasNoReasonThenItIsRefused()
		=> Reason
			.Given()
			.When(_ => new IntegrationFactAttribute(Justification, " "))
			.ThenThrows<ArgumentException>(e => e.Message.Should().Contain("reason"));

	[Fact]
	public Task WhenIntegrationFactIsDeclaredThenItKeepsItsJustificationAndReason()
		=> new IntegrationFactAttribute(Justification, Reason)
			.Given()
			.When(x => (x.Justification, x.Reason))
			.Then(declared => declared.Should().Be((Justification, Reason)));

	[Fact]
	public Task WhenTestStartsAChildProcessThenItsJustificationSaysSo()
		=> new IntegrationFactAttribute(IntegrationJustification.DiskIo | IntegrationJustification.ChildProcess, Reason)
			.Given()
			.When(x => x.Justification.ToString())
			.Then(justification => justification.Should().Be("DiskIo, ChildProcess"));

	[Fact]
	public Task WhenTestNeedsADisplayThenItsJustificationSaysSo()
		=> new IntegrationFactAttribute(IntegrationJustification.Display, Reason)
			.Given()
			.When(x => x.Justification.ToString())
			.Then(justification => justification.Should().Be("Display"));

	[Fact]
	public Task WhenIntegrationFactIsDerivedThenItKeepsTheJustificationAndReasonItNames()
		=> new MessageBusFactAttribute()
			.Given()
			.When(x => (x.Justification, x.Reason))
			.Then(declared => declared.Should().Be((Justification, Reason)));

	[Fact]
	public Task WhenIntegrationTheoryIsDerivedThenItKeepsTheJustificationAndReasonItNames()
		=> new MessageBusTheoryAttribute()
			.Given()
			.When(x => (x.Justification, x.Reason))
			.Then(declared => declared.Should().Be((Justification, Reason)));

	[Fact]
	public Task WhenIntegrationFactIsDerivedThenItsSourceIsWhereItIsApplied()
		=> Reason
			.Given()
			.When(_ => (Applied: SourceOf(new MessageBusFactAttribute()), Expected: Here()))
			.Then(source => source.Applied.Should().Be(source.Expected));

	[Fact]
	public Task WhenIntegrationTheoryIsDerivedThenItsSourceIsWhereItIsApplied()
		=> Reason
			.Given()
			.When(_ => (Applied: SourceOf(new MessageBusTheoryAttribute()), Expected: Here()))
			.Then(source => source.Applied.Should().Be(source.Expected));

#if !INTEGRATION
	[Fact]
	public Task WhenMarkerIsAbsentThenTheGateIsClosed()
		=> Reason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeFalse());

	[Fact]
	public Task WhenMarkerIsAbsentThenIntegrationFactIsSkippedWithJustificationAndReason()
		=> new IntegrationFactAttribute(Justification, Reason)
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((GateMessage, null, null, null)));

	[Fact]
	public Task WhenMarkerIsAbsentThenIntegrationFactIgnoresItsOwnSkipCondition()
		=> new IntegrationFactAttribute(Justification, Reason) { Skip = OwnSkip, SkipUnless = nameof(Applies), SkipType = typeof(IntegrationTests) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((GateMessage, null, null, null)));

	[Fact]
	public Task WhenMarkerIsAbsentThenIntegrationTheoryIgnoresItsOwnSkipCondition()
		=> new IntegrationTheoryAttribute(Justification, Reason) { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((GateMessage, null, null, null)));

	[Fact]
	public Task WhenMarkerIsAbsentThenDerivedIntegrationFactIsSkippedWithItsJustificationAndReason()
		=> new MessageBusFactAttribute { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((GateMessage, null, null, null)));

	[Fact]
	public Task WhenMarkerIsAbsentThenDerivedIntegrationTheoryIsSkippedWithItsJustificationAndReason()
		=> new MessageBusTheoryAttribute { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((GateMessage, null, null, null)));
#else
	[Fact]
	public Task WhenMarkerIsPresentThenIntegrationFactIsNotSkipped()
		=> new IntegrationFactAttribute(Justification, Reason)
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((null, null, null, null)));

	[Fact]
	public Task WhenMarkerIsPresentThenIntegrationFactAppliesItsOwnSkipCondition()
		=> new IntegrationFactAttribute(Justification, Reason) { Skip = OwnSkip, SkipUnless = nameof(Applies), SkipType = typeof(IntegrationTests) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, nameof(Applies), null, typeof(IntegrationTests))));

	[Fact]
	public Task WhenMarkerIsPresentThenIntegrationTheoryAppliesItsOwnSkipCondition()
		=> new IntegrationTheoryAttribute(Justification, Reason) { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, null, nameof(Applies), null)));

	[Fact]
	public Task WhenMarkerIsPresentThenDerivedIntegrationFactAppliesItsOwnSkipCondition()
		=> new MessageBusFactAttribute { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, null, nameof(Applies), null)));

	[Fact]
	public Task WhenMarkerIsPresentThenDerivedIntegrationTheoryAppliesItsOwnSkipCondition()
		=> new MessageBusTheoryAttribute { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, null, nameof(Applies), null)));
#endif

	[MessageBusFact]
	public Task WhenMarkerIsPresentThenDerivedIntegrationFactRuns()
		=> Reason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[MessageBusTheory]
	[InlineData(1)]
	[InlineData(2)]
	public Task WhenMarkerIsPresentThenDerivedIntegrationTheoryRuns(int row)
		=> row
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[IntegrationFact(IntegrationJustification.DiskIo, "Proves an integration build runs integration facts")]
	public Task WhenMarkerIsPresentThenIntegrationFactRuns()
		=> Reason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[IntegrationFact(IntegrationJustification.DiskIo, "Proves the gate outranks a test's own condition", Skip = OwnSkip, SkipUnless = nameof(Applies))]
	public Task WhenOwnSkipConditionWouldRunTheTestThenOnlyAnIntegrationBuildRunsIt()
		=> Reason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[IntegrationTheory(IntegrationJustification.DiskIo, "Proves an integration build runs every integration theory row")]
	[InlineData(1)]
	[InlineData(2)]
	public Task WhenMarkerIsPresentThenIntegrationTheoryRuns(int row)
		=> row
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[IntegrationTheory(IntegrationJustification.NetworkIo, "Proves theory data that needs integration skips the theory rather than failing it")]
	[MemberData(nameof(RowsNeedingIntegration))]
	public Task WhenTheoryDataNeedsIntegrationThenOnlyAnIntegrationBuildRunsIt(int row)
		=> row
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	private static (string? Skip, string? SkipUnless, string? SkipWhen, Type? SkipType) SkippingOf(IFactAttribute attribute)
		=> (attribute.Skip, attribute.SkipUnless, attribute.SkipWhen, attribute.SkipType);

	private static (string? File, int? Line) SourceOf(IFactAttribute attribute)
		=> (attribute.SourceFilePath, attribute.SourceLineNumber);

	private static (string? File, int? Line) Here([CallerFilePath] string? file = null, [CallerLineNumber] int line = -1)
		=> (file, line);
}
