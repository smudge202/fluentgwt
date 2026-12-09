using AwesomeAssertions;
using Xunit;

namespace FluentGwt.Tests;

public sealed partial class GivenTests
{
	[Fact]
	public Task WhenChainStateOrAnUntargetedChainIsUsedThenItIsObsolete()
		=> Context
			.Given()
			.When(_ => Fixture.ChainStateMembers())
			.Then(members => members.Should().HaveCount(22).And.OnlyContain(x => x.IsDefined(typeof(ObsoleteAttribute), inherit: false)));
}
