using AwesomeAssertions;
using Xunit;

namespace FluentGwt.Tests;

public sealed partial class IntegrationTests
{
	internal const RenderingJustification Rendering = RenderingJustification.Window | RenderingJustification.Gpu;
	internal const string RenderingReason = "Opens a real window and draws frames";
#if !INTEGRATION
	private const string RenderingGateMessage = "Integration disabled (built without FluentGwtIntegration=true). Justification: Window, Gpu. Reason: Opens a real window and draws frames";
#endif

	[Fact]
	public Task WhenConsumerJustificationIsZeroThenItIsRefused()
		=> RenderingReason
			.Given()
			.When(_ => new IntegrationFactAttribute<RenderingJustification>(default, RenderingReason))
			.ThenThrows<ArgumentException>(e => e.Message.Should().Contain("justification"));

	[Fact]
	public Task WhenConsumerJustifiedFactHasNoReasonThenItIsRefused()
		=> RenderingReason
			.Given()
			.When(_ => new IntegrationTheoryAttribute<RenderingJustification>(Rendering, " "))
			.ThenThrows<ArgumentException>(e => e.Message.Should().Contain("reason"));

	[Fact]
	public Task WhenConsumerJustifiedFactIsDeclaredThenItKeepsItsJustificationAndReason()
		=> new IntegrationFactAttribute<RenderingJustification>(Rendering, RenderingReason)
			.Given()
			.When(x => (x.Justification, x.Reason))
			.Then(declared => declared.Should().Be((Rendering, RenderingReason)));

	[Fact]
	public Task WhenConsumerJustifiedFactIsDerivedThenItKeepsTheJustificationAndReasonItNames()
		=> new WindowFactAttribute()
			.Given()
			.When(x => (x.Justification, x.Reason))
			.Then(declared => declared.Should().Be((Rendering, RenderingReason)));

#if !INTEGRATION
	[Fact]
	public Task WhenMarkerIsAbsentThenConsumerJustifiedFactIsSkippedNamingTheConsumerFlags()
		=> new IntegrationFactAttribute<RenderingJustification>(Rendering, RenderingReason) { Skip = OwnSkip, SkipUnless = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((RenderingGateMessage, null, null, null)));

	[Fact]
	public Task WhenMarkerIsAbsentThenConsumerJustifiedTheoryIsSkippedNamingTheConsumerFlags()
		=> new IntegrationTheoryAttribute<RenderingJustification>(Rendering, RenderingReason) { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((RenderingGateMessage, null, null, null)));
#else
	[Fact]
	public Task WhenMarkerIsPresentThenConsumerJustifiedFactAppliesItsOwnSkipCondition()
		=> new IntegrationFactAttribute<RenderingJustification>(Rendering, RenderingReason) { Skip = OwnSkip, SkipUnless = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, nameof(Applies), null, null)));

	[Fact]
	public Task WhenMarkerIsPresentThenConsumerJustifiedTheoryAppliesItsOwnSkipCondition()
		=> new IntegrationTheoryAttribute<RenderingJustification>(Rendering, RenderingReason) { Skip = OwnSkip, SkipWhen = nameof(Applies) }
			.Given()
			.When(x => SkippingOf(x))
			.Then(skipping => skipping.Should().Be((OwnSkip, null, nameof(Applies), null)));
#endif

	[IntegrationFact<RenderingJustification>(Rendering, "Proves an integration build runs consumer-justified facts")]
	public Task WhenMarkerIsPresentThenConsumerJustifiedFactRuns()
		=> RenderingReason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[IntegrationTheory<RenderingJustification>(Rendering, "Proves an integration build runs every consumer-justified theory row")]
	[InlineData(1)]
	[InlineData(2)]
	public Task WhenMarkerIsPresentThenConsumerJustifiedTheoryRuns(int row)
		=> row
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());

	[WindowFact]
	public Task WhenMarkerIsPresentThenDerivedConsumerJustifiedFactRuns()
		=> RenderingReason
			.Given()
			.When(_ => IntegrationGate.IsOpen)
			.Then(open => open.Should().BeTrue());
}
