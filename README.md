# FluentGwt

[![NuGet](https://img.shields.io/nuget/v/FluentGwt?logo=nuget&label=nuget)](https://www.nuget.org/packages/FluentGwt)
[![Downloads](https://img.shields.io/nuget/dt/FluentGwt?logo=nuget&label=downloads)](https://www.nuget.org/packages/FluentGwt)
[![CI (dev)](https://github.com/smudge202/fluentgwt/actions/workflows/ci.yml/badge.svg?branch=dev)](https://github.com/smudge202/fluentgwt/actions/workflows/ci.yml?query=branch%3Adev)
[![CI (main)](https://github.com/smudge202/fluentgwt/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/smudge202/fluentgwt/actions/workflows/ci.yml?query=branch%3Amain)
[![Licence: Apache-2.0](https://img.shields.io/badge/licence-Apache--2.0-blue)](https://github.com/smudge202/fluentgwt/blob/main/LICENSE)
[![.NET 10 | 11](https://img.shields.io/badge/.NET-10%20%7C%2011-512BD4)](https://dotnet.microsoft.com/)

Given/When/Then for .NET tests, written as one expression per fact.

```csharp
[Fact]
public Task WhenStockIsAvailableThenOrderIsAccepted()
	=> Context
		.GivenOrdering()
		.GivenStock(5)
		.WhenPlacingOrder(x => x.Quantity = 2)
		.Then(result => result.Status.Should().Be(PlacementStatus.Accepted));
```

Targets .NET 10 and .NET 11.

## The pattern

A test class is a `sealed partial class` split by aspect:

| File | Holds |
|---|---|
| `OrderTests.cs` | the facts, as expression-bodied one-liners |
| `OrderTests.Fixture.cs` | an `internal sealed class Fixture`, exposed as `private Fixture Context { get; } = new();` |
| `OrderTests.Fluent.cs` | the Given and When steps, as extension methods |

```csharp
public sealed partial class OrderTests
{
	private Fixture Context { get; } = new();

	internal sealed class Fixture : ServiceFixture
	{
		public Mock<Warehouse> Warehouse { get; } = new(MockBehavior.Strict);
		public PlaceOrder Order { get; } = new("SKU-1", 1);
	}
}

internal static class OrderTestsFluent
{
	public static Given<Fixture> GivenOrdering(this Fixture fixture)
		=> fixture
			.Given(x => x.Services.AddOrdering())
			.Given(x => x.Services.Override(x.Warehouse.Object));

	public static Given<Fixture> GivenStock(this Given<Fixture> given, int available)
		=> given.Given(x => x.Warehouse
			.Setup(m => m.Available(x.Order.Sku, It.IsAny<CancellationToken>()))
			.ReturnsAsync(available));

	public static When<Fixture, PlacementResult> WhenPlacingOrder(this Given<Fixture> given, Action<PlaceOrder>? change = null)
		=> given.When(x =>
		{
			change?.Invoke(x.Order);
			return x.Resolve<PlaceOrderHandler>().Place(x.Order);
		});
}
```

## Given

- `target.Given(x => ...)` declares a step. Nothing runs until the chain is awaited, then every
  step runs once, in the order written. Steps can be sync, `Task` or `ValueTask`.
- A step may return a value, or a `Task<Result>` or `ValueTask<Result>`. A task is awaited before
  the next step; the value is ignored.
- A value that later steps need lives on the fixture: set it in a step, or declare it as a property.
- `.And(x => ...)` after a Given is another step, for reading.
- A simple test needs no fixture: `value.Given()` starts a chain on any value.

## When

- `.When(x => ...)` is the act. It runs exactly once, after every Given.
- An act that returns a value — sync, `Task<Result>` or `ValueTask<Result>` — passes that value to
  the assertions.
- `.And(x => ...)` after a When is a further act step that keeps the result; `.AndResult(x => ...)`
  replaces it.
- `.WhenResolving<Service>()` resolves a service from a `ServiceFixture`.

## Then

- `.Then(result => ...)` asserts on the act's result, or on the fixture when the act has none.
- `.Then((x, result) => ...)` gets both; `.ThenFixture(x => ...)` gets the fixture after an act
  with a result.
- `.And(...)` after a Then is a further assertion; `.AndFixture(...)` asserts on the fixture.
  Assertions run in order and the first failure stops the rest.
- The chain is awaitable and converts to `Task`, so a fact returns it directly.

### Expecting an exception

```csharp
.WhenDecoding(x => x.Frame[..^1])
.ThenThrows<MalformedFrameException>(e => e.Offset.Should().BeGreaterThan(0))
.And(x => x.Metrics.Verify(m => m.Rejected(), Times.Once));
```

- `ThenThrows<Failure>()` passes for `Failure` or a derived type; `ThenThrowsExactly<Failure>()`
  for that type alone.
- Only the act is inside the expectation. A Given that throws fails the test as itself, however
  well its type matches. `ThenArrangementFails<Failure>()` is the deliberate way to expect
  arrangement to fail.

## ServiceFixture

Derive the fixture from `ServiceFixture` to compose and resolve through a real container.

- Register freely on `Services` during arrangement. The first resolution builds the provider and
  locks the collection: registering afterwards throws, naming every type resolved so far, so a
  Given that resolved too early is easy to find.
- The provider validates on build and validates scopes by default. Turn `ValidateOnBuild` off to
  compose a deliberately partial graph.
- `IsResolvable<Service>()` answers through the real provider, for resolvable-first tests.
- `Services.Override(...)` replaces **every** registration of a service, not just the last — so
  `IEnumerable<Service>` holds only the override. Type and factory overrides keep the original's
  lifetime; keyed overrides touch only their key.
- `.Deferred()` after a Given runs it after every immediate Given, so a Given that resolves can sit
  anywhere without locking out registrations written after it.
- `OnTeardown(token => ...)` registers cleanup, run in reverse order at the end of the chain on
  every path. `Cancellation` is signalled first, so background work can stop. A teardown failure
  never hides the test's own: both together arrive as one `AggregateException`, the test's first.
- `Configuration` reads `appsettings.json`, `appsettings.{environment}.json`, user secrets and
  environment variables; `Configure(key, value)` overrides a value for this fixture only.
- `Time` is a `FakeTimeProvider` registered as `TimeProvider`; `Time.Advance(...)` moves it. It
  replaces a registration of `TimeProvider.System`, so a product that registers the wall clock
  itself still runs on the fixture's. To keep the wall clock, register it through a factory:
  `AddSingleton<TimeProvider>(_ => TimeProvider.System)`.
- Nothing moves `Time` but the test, so a step waiting on it (a delay, a retry back-off, a
  `PeriodicTimer`) would wait forever. Instead the test fails once a timer set in the current step
  has gone unfired for 5 seconds, naming both ways out. `FluentGwt:FrozenTimeLimit` changes the
  limit in seconds, and 0 turns the check off. It is skipped while a debugger is attached.
- `Logs` captures every log record for assertions; warnings and above also go to the test output
  (`FluentGwt:LogLevel` changes that).
- `WaitForLog(record => ...)` waits for a record logged from another thread, such as a background
  service ticking on `Time`, and returns it. Only records written since the current step began
  count, so an earlier tick cannot satisfy it. After 5 seconds it fails listing the records of the
  step and those before it; `FluentGwt:LogWaitLimit` changes the limit in seconds, and 0 waits
  without one. There is no limit while a debugger is attached.

  ```csharp
  .When(x => x.Time.Advance(TimeSpan.FromSeconds(1)))
  .Then(x => x.WaitForLog(r => r.Message == "Ticked"))
  ```

### Seeds and test data

Every fixture has a `Seed`: fresh each run, fixed by overriding `FixedSeed`, or forced by setting
`FluentGwtSeed` in configuration. A failing test writes its seed to the test output —
`FluentGwt seed: 1234567 (fresh; replay with FluentGwtSeed=1234567)` — so the failure can be
replayed. `TestId` is a short identifier derived from the seed and the test, for naming isolated
resources such as a scratch database.

With **FluentGwt.Bogus**, `x.Fake` and `x.Random` generate data from that seed (locale `en_GB`,
or `FluentGwt:Locale`). They are extension properties, so inside the fixture class itself they
are reached as `this.Fake`.

## Packages

| Package | NuGet | Adds |
|---|---|---|
| `FluentGwt` | [![FluentGwt](https://img.shields.io/nuget/v/FluentGwt?label=)](https://www.nuget.org/packages/FluentGwt) | the chain, `ServiceFixture`, overrides, configuration, seeds, time, logging, and the FG0001–FG0004 analysers |
| `FluentGwt.Xunit` | [![FluentGwt.Xunit](https://img.shields.io/nuget/v/FluentGwt.Xunit?label=)](https://www.nuget.org/packages/FluentGwt.Xunit) | the test's cancellation token and identity, integration gating, `FixtureData`, test output |
| `FluentGwt.AspNetCore` | [![FluentGwt.AspNetCore](https://img.shields.io/nuget/v/FluentGwt.AspNetCore?label=)](https://www.nuget.org/packages/FluentGwt.AspNetCore) | `ApplicationHost`: the app under test, in memory or on real sockets, with stubbed authentication |
| `FluentGwt.Http` | [![FluentGwt.Http](https://img.shields.io/nuget/v/FluentGwt.Http?label=)](https://www.nuget.org/packages/FluentGwt.Http) | `RedirectHttp`, sending `HttpClient` traffic to a host or handler of the test's choosing |
| `FluentGwt.Bogus` | [![FluentGwt.Bogus](https://img.shields.io/nuget/v/FluentGwt.Bogus?label=)](https://www.nuget.org/packages/FluentGwt.Bogus) | `x.Fake` and `x.Random` |
| `FluentGwt.Moq` | [![FluentGwt.Moq](https://img.shields.io/nuget/v/FluentGwt.Moq?label=)](https://www.nuget.org/packages/FluentGwt.Moq) | `Services.Stub<Service>()`, a `Mock<Service>` that replaces every registration |

### Redirecting HTTP

```csharp
x.Services.RedirectHttp<Weather>().RespondingWith(_ => new HttpResponseMessage(HttpStatusCode.OK));
```

`RedirectHttp<Client>()` takes the first type argument given to `AddHttpClient`: for
`AddHttpClient<Weather, HttpWeather>()` that is `Weather`, which the client is named after.
Naming a type that is not registered fails the test when the first client is created, rather than
letting the request reach the network.

### Integration tests

```csharp
[IntegrationFact(IntegrationJustification.NetworkIo, "Publishes to the real message bus")]
public Task WhenOrderIsPublishedThenDispatchConsumesIt() => ...
```

An integration test says what makes it one and why. It is reported as skipped unless the test
project is built with `-p:FluentGwtIntegration=true`, which also defines `INTEGRATION` for code
that only an integration build can compile. A theory is skipped once per data row, so a run reports
the same total in either build; one whose data source itself needs integration, and throws without
it, is skipped as one test. In an integration build, a `ServiceFixture`'s hosted
services start before the act and stop at teardown.

A test that applies only in some environments says so with xunit's own skip properties, which take
effect in an integration build:

```csharp
public static bool IsWindows => OperatingSystem.IsWindows();

[IntegrationFact(IntegrationJustification.ChildProcess, "Runs the POSIX launcher", Skip = "POSIX only", SkipWhen = nameof(IsWindows))]
public Task WhenLaunchedThenShellRuns() => ...
```

Tests that share a justification and reason can name them once, in an attribute of the project's
own:

```csharp
internal sealed class ServerProcessFactAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
	: IntegrationFactAttribute(IntegrationJustification.ChildProcess, "Starts the built server over stdio", sourceFilePath, sourceLineNumber);

[ServerProcessFact]
public Task WhenServerStartsThenItListsItsTools() => ...
```

Pass the caller file and line through, so each test is reported at its own declaration.
`IntegrationTheoryAttribute` derives the same way.

A project whose tests need a justification `IntegrationJustification` does not name brings its own
flags enum, and the skip message names its flags:

```csharp
[Flags]
internal enum RenderingJustification { None = 0, Window = 1, Gpu = 2 }

[IntegrationFact<RenderingJustification>(RenderingJustification.Window | RenderingJustification.Gpu, "Opens a real window and draws frames")]
public Task WhenGameRunsThenTheSquareIsDrawn() => ...
```

`IntegrationTheory<Justifications>` works the same way, and both derive like the non-generic forms.

### Theory data from the fixture

```csharp
public static TheoryData<FixtureRow<PlaceOrder>> InvalidOrders => new FixtureData<Fixture, PlaceOrder>
{
	{ "zero quantity", x => x.Order with { Quantity = 0 } },
	{ "negative quantity", x => x.Order with { Quantity = -1 } },
};

[Theory, MemberData(nameof(InvalidOrders))]
public Task WhenOrderIsInvalidThenItIsRejected(FixtureRow<PlaceOrder> order)
	=> Context
		.GivenOrdering()
		.Given(order, (x, invalid) => x.Order = invalid)
		.WhenPlacingOrder()
		.Then(result => result.Status.Should().Be(PlacementStatus.Invalid));
```

Rows display by label and are evaluated against the test's own fixture.

## Verifying a package

Each release is built, tested and packed by this repository's publish workflow from a tag on
`main`, and the workflow attests every `.nupkg`, every `.snupkg` and every assembly inside them.
The GitHub CLI checks an attestation.

The packages attached to the GitHub release are the bytes that were built, and verify as they are:

```
gh release download v2.0.1 --repo smudge202/fluentgwt --pattern 'FluentGwt.2.0.1.nupkg'
gh attestation verify FluentGwt.2.0.1.nupkg --repo smudge202/fluentgwt
```

A package downloaded from nuget.org does not verify, because nuget.org adds its repository
signature (`.signature.p7s`) when the package is pushed, which changes its digest. The signature
leaves the assemblies untouched, so verify those instead:

```
curl -fsSL -o FluentGwt.2.0.1.nupkg https://www.nuget.org/api/v2/package/FluentGwt/2.0.1
unzip -o FluentGwt.2.0.1.nupkg lib/net10.0/FluentGwt.dll
gh attestation verify lib/net10.0/FluentGwt.dll --repo smudge202/fluentgwt
```

The copy restore puts in the NuGet cache, such as
`~/.nuget/packages/fluentgwt/2.0.1/lib/net10.0/FluentGwt.dll`, verifies the same way. Add
`--signer-workflow smudge202/fluentgwt/.github/workflows/publish.yml` to require that the
attestation came from the publish workflow rather than any workflow in the repository.

## Building

```
dotnet test --solution FluentGwt.slnx
dotnet test --solution FluentGwt.slnx -p:FluentGwtIntegration=true
```

xunit v3 on Microsoft.Testing.Platform, opted into by the root `global.json`.
`docs/spec.md` is the behavioural specification the library is built from.
