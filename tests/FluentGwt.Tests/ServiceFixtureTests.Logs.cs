using AwesomeAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;
using Xunit;

namespace FluentGwt.Tests;

public sealed partial class ServiceFixtureTests
{
	[Fact]
	public Task WhenRecordIsLoggedFromAnotherThreadThenWaitingForItReturnsIt()
		=> Context
			.GivenChain(x => x.Subject
				.Given(s => s.Services.AddSingleton<Ticker>())
				.Given(s => s.Resolve<Ticker>().Start())
				.When(s => s.Time.Advance(Ticker.Interval))
				.Then(async s => x.Asserted = await s.WaitForLog(r => r.Message == Ticker.Message)))
			.WhenExecutingTheChainCapturingFailure()
			.Then(x => x.Failure.Should().BeNull())
			.And(x => x.Asserted.Should().BeOfType<FakeLogRecord>().Which.Message.Should().Be(Ticker.Message));

	[Fact]
	public Task WhenRecordIsLoggedInTheStepBeforeWaitingThenWaitingForItReturnsIt()
		=> Context
			.GivenChain(x => x.Subject
				.Given(s => s.Configure(LogWaitLimit, "0.2"))
				.When(s => s.Resolve<ILogger<Clock>>().LogInformation("Ticked"))
				.Then(async s => x.Asserted = await s.WaitForLog(r => r.Message == "Ticked")))
			.WhenExecutingTheChainCapturingFailure()
			.Then(x => x.Failure.Should().BeNull())
			.And(x => x.Asserted.Should().BeOfType<FakeLogRecord>());

	[Fact]
	public Task WhenMatchingRecordWasLoggedBeforeTheStepThenWaitingFailsListingIt()
		=> Context
			.GivenChain(x => x.Subject
				.Given(s => s.Configure(LogWaitLimit, "0.2"))
				.Given(s => s.Resolve<ILogger<Clock>>().LogInformation("Ticked early"))
				.When(_ => { })
				.Then(s => s.WaitForLog(r => r.Message == "Ticked early")))
			.WhenExecutingTheChainCapturingFailure()
			.Then(x => x.Failure.Should().BeOfType<TimeoutException>()
				.Which.Message.Should().Contain("Ticked early").And.Contain("before this step").And.Contain(LogWaitLimit));

	[Fact]
	public Task WhenNoRecordMatchesThenWaitingFailsListingTheRecordsOfTheStep()
		=> Context
			.GivenChain(x => x.Subject
				.Given(s => s.Configure(LogWaitLimit, "0.2"))
				.When(s => s.Resolve<ILogger<Clock>>().LogWarning("Tocked"))
				.Then(s => s.WaitForLog(r => r.Message == "Ticked")))
			.WhenExecutingTheChainCapturingFailure()
			.Then(x => x.Failure.Should().BeOfType<TimeoutException>()
				.Which.Message.Should().Contain("0.2s").And.Contain("Warning").And.Contain("Tocked").And.Contain(LogWaitLimit));

	[Fact]
	public Task WhenLogWaitLimitIsInvalidThenWaitingFailsSayingWhy()
		=> Context
			.GivenChain(x => x.Subject
				.Given(s => s.Configure(LogWaitLimit, "soon"))
				.When(_ => { })
				.Then(s => s.WaitForLog(_ => true)))
			.WhenExecutingTheChainCapturingFailure()
			.Then(x => x.Failure.Should().BeOfType<InvalidOperationException>()
				.Which.Message.Should().Contain(LogWaitLimit).And.Contain("soon"));
}
