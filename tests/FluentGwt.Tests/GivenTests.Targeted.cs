using AwesomeAssertions;
using Xunit;

namespace FluentGwt.Tests;

public sealed partial class GivenTests
{
	[Fact]
	public Task WhenTargetIsGivenThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given())
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenATransitionThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(s => s.Part = x.First))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenAnAsyncTransitionThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(async s => s.Part = await Subject.NewPartLater()))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenASynchronousMethodGroupThenItRuns()
		=> Context
			.Given()
			.When(async x =>
			{
				await x.Subject.Given(Subject.Arrange).When(_ => { }).Then(_ => { });
				return x.Subject.Part;
			})
			.Then(part => part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenAValueTaskMethodGroupThenItRuns()
		=> Context
			.Given()
			.When(async x =>
			{
				await x.Subject.Given(Subject.ArrangeLater).When(_ => { }).Then(_ => { });
				return x.Subject.Part;
			})
			.Then(part => part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenACancellableValueTaskMethodGroupThenItRuns()
		=> Context
			.Given()
			.When(async x =>
			{
				await x.Subject.Given(Subject.ArrangeCancellably).When(_ => { }).Then(_ => { });
				return x.Subject.Part;
			})
			.Then(part => part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetedChainWithoutTransitionsExecutesThenItCompletes()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given())
			.Then(x => x.Subject.Part.Should().BeNull());

	[Fact]
	public Task WhenTargetIsGivenATransitionThenItDoesNotRunUntilExecution()
		=> Context
			.Given()
			.When(x => x.Subject.Given(s => s.Part = x.First))
			.ThenFixture(x => x.Subject.Part.Should().BeNull());

	[Fact]
	public Task WhenTargetIsGivenAnAsyncTransitionThenItDoesNotRunUntilExecution()
		=> Context
			.Given()
			.When(x => x.Subject.Given(async s => s.Part = await Subject.NewPartLater()))
			.ThenFixture(x => x.Subject.Part.Should().BeNull());

	[Fact]
	public Task WhenTargetedChainExecutesThenItsTransitionRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First))
			.Then(x => x.Subject.Part.Should().BeSameAs(x.First));

	[Fact]
	public Task WhenTargetedTransitionIsExtendedThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(s => s.Part = x.First).Given(s => s.Part!.Value = x.Value))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetedAsyncTransitionIsExtendedThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(async s => s.Part = await Subject.NewPartLater()).Given(s => s.Part!.Value = x.Value))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetedTransitionIsExtendedAsynchronouslyThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(s => s.Part = x.First).Given(async s => s.Part!.Value = await Subject.ValueLater(x.Value)))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenTargetedAsyncTransitionIsExtendedAsynchronouslyThenAChainIsReturned()
		=> Context
			.Given()
			.When(x => x.Subject.Given(async s => s.Part = await Subject.NewPartLater()).Given(async s => s.Part!.Value = await Subject.ValueLater(x.Value)))
			.Then(chain => chain.Should().NotBeNull());

	[Fact]
	public Task WhenExtendedTargetedChainExecutesThenTransitionsRunInOrder()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(s => s.Part!.Value = x.Value))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenExtendedAsyncTargetedChainExecutesThenTransitionsRunInOrder()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(async s => s.Part = await Subject.NewPartLater()).Given(async s => s.Part!.Value = await Subject.ValueLater(x.Value)))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));
}
