using AwesomeAssertions;
using Xunit;

namespace FluentGwt.Tests;

public sealed partial class GivenTests
{
	[Fact]
	public Task WhenTargetIsGivenATransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s =>
			{
				s.Part = x.First;
				return s.Part;
			}))
			.Then(x => x.Subject.Part.Should().BeSameAs(x.First));

	[Fact]
	public Task WhenTargetIsGivenAnAsyncTransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(async s =>
			{
				s.Part = await Subject.NewPartLater();
				return s.Part;
			}))
			.Then(x => x.Subject.Part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenACancellableAsyncTransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(async (s, cancellationToken) =>
			{
				s.Part = await Subject.NewPartLater().WaitAsync(cancellationToken);
				return s.Part;
			}))
			.Then(x => x.Subject.Part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenAMethodGroupThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(Subject.ArrangeAndReturn))
			.Then(x => x.Subject.Part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenAValueTaskOfValueMethodGroupThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(Subject.ArrangeAndReturnLaterAsValueTask))
			.Then(x => x.Subject.Part.Should().NotBeNull());

	[Fact]
	public Task WhenTargetIsGivenATransitionReturningATaskOfValueThenItIsAwaited()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => Subject.ArrangeAndReturnLater(s)).Given(s => s.Part!.Value = x.Value))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenTargetIsGivenATransitionReturningAValueTaskOfValueThenItIsAwaited()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => Subject.ArrangeAndReturnLaterAsValueTask(s)).Given(s => s.Part!.Value = x.Value))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithATransitionThatReturnsAValueThenItReceivesTheTarget()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(s =>
			{
				s.Part!.Value = x.Value;
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAnAsyncTransitionThatReturnsAValueThenItReceivesTheTarget()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(async s =>
			{
				s.Part!.Value = await Subject.ValueLater(x.Value);
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithACancellableAsyncTransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(async (s, cancellationToken) =>
			{
				s.Part!.Value = await Subject.ValueLater(x.Value).WaitAsync(cancellationToken);
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAnExplicitlyTypedTransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given((Subject s) =>
			{
				s.Part!.Value = x.Value;
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAnExplicitlyTypedAsyncTransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(async (Subject s) =>
			{
				s.Part!.Value = await Subject.ValueLater(x.Value);
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAMethodGroupThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(Subject.ArrangeAndReturn))
			.Then(x => x.Subject.Part.Should().NotBeSameAs(x.First));

	[Fact]
	public Task WhenChainIsExtendedWithAValueTaskOfValueMethodGroupThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(Subject.ArrangeAndReturnLaterAsValueTask))
			.Then(x => x.Subject.Part.Should().NotBeSameAs(x.First));

	[Fact]
	public Task WhenChainIsExtendedWithATransitionReturningATaskOfValueThenItIsAwaited()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(s => Subject.ArrangeAndReturnLater(s)).Given(s => s.Part!.Value = x.Value))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithATransitionReturningAValueTaskOfValueThenItIsAwaited()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).Given(s => Subject.ArrangeAndReturnLaterAsValueTask(s)).Given(s => s.Part!.Value = x.Value))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAndAndATransitionThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).And(async s =>
			{
				s.Part!.Value = await Subject.ValueLater(x.Value);
				return s.Part;
			}))
			.Then(x => x.Subject.Part!.Value.Should().Be(x.Value));

	[Fact]
	public Task WhenChainIsExtendedWithAndAndAMethodGroupThatReturnsAValueThenItRuns()
		=> Context
			.Given()
			.WhenExecuting(x => x.Subject.Given(s => s.Part = x.First).And(Subject.ArrangeAndReturn))
			.Then(x => x.Subject.Part.Should().NotBeSameAs(x.First));
}
