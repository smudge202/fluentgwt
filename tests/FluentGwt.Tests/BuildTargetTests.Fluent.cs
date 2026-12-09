using Fixture = FluentGwt.Tests.BuildTargetTests.Fixture;

namespace FluentGwt.Tests;

internal static class BuildTargetTestsFluent
{
	private static readonly string[] _Packed = ["FluentGwt", "FluentGwt.Xunit"];

	private const string Program = """
		using System.Reflection;

		var assembly = Assembly.GetEntryAssembly()!;
		Console.WriteLine(string.Join(' ', new[]
		{
		#if INTEGRATION
			"INTEGRATION",
		#endif
		#if DEBUG
			"DEBUG",
		#endif
		#if TRACE
			"TRACE",
		#endif
		#if NET10_0
			"NET10_0",
		#endif
			$"MARKER={assembly.IsDefined(typeof(FluentGwt.IntegrationEnabledAttribute))}",
			$"RUNNER={assembly.IsDefined(typeof(FluentGwt.XunitTestRunnerAttribute))}",
		}));
		""";

	public static Given<Fixture> GivenSampleImportingTheTargets(this Fixture fixture)
		=> fixture.Given(async (x, cancellationToken) =>
		{
			x.Sample = x.Scratch();
			var xunit = Path.Combine(x.Repository, "src", "FluentGwt.Xunit");
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Program.cs"), Program, cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Sample.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<OutputType>Exe</OutputType>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="{Path.Combine(xunit, "FluentGwt.Xunit.csproj")}" />
					</ItemGroup>
					<Import Project="{Path.Combine(xunit, "buildTransitive", "FluentGwt.Xunit.targets")}" />
				</Project>
				""", cancellationToken);
		});

	public static Given<Fixture> GivenPackedLibraryReferencedThroughAHelperLibrary(this Fixture fixture)
		=> fixture.Given(async (x, cancellationToken) =>
		{
			var root = x.Scratch();
			var feed = Path.Combine(root, "feed");
			var version = $"0.0.0-build.{x.TestId}";
			x.Environment["NUGET_PACKAGES"] = Path.Combine(root, "packages");
			foreach (var project in _Packed)
				await x.Dotnet(x.Repository, $"pack src/{project}/{project}.csproj -o \"{feed}\" --artifacts-path \"{Path.Combine(root, "artifacts")}\" -p:MinVerVersionOverride={version} -p:TreatWarningsAsErrors=false", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(root, "nuget.config"), $"""
				<configuration>
					<packageSources>
						<clear />
						<add key="local" value="{feed}" />
						<add key="nuget.org" value="https://api.nuget.org/v3/index.json" />
					</packageSources>
				</configuration>
				""", cancellationToken);
			var helpers = Path.Combine(root, "Helpers");
			Directory.CreateDirectory(helpers);
			await File.WriteAllTextAsync(Path.Combine(helpers, "Helpers.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<TargetFramework>net10.0</TargetFramework>
					</PropertyGroup>
					<ItemGroup>
						<PackageReference Include="FluentGwt.Xunit" Version="{version}" />
					</ItemGroup>
				</Project>
				""", cancellationToken);
			x.Sample = Path.Combine(root, "App");
			Directory.CreateDirectory(x.Sample);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Program.cs"), Program, cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "App.csproj"), """
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<OutputType>Exe</OutputType>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="../Helpers/Helpers.csproj" />
					</ItemGroup>
				</Project>
				""", cancellationToken);
		});

	public static Given<Fixture> GivenHostLoadingATestAssemblyThatIsNotTheEntryAssembly(this Fixture fixture)
		=> fixture.Given(async (x, cancellationToken) =>
		{
			var root = x.Scratch();
			var tests = Path.Combine(root, "Tests");
			x.Sample = Path.Combine(root, "Host");
			Directory.CreateDirectory(tests);
			Directory.CreateDirectory(x.Sample);
			await File.WriteAllTextAsync(Path.Combine(tests, "Tests.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
						<Nullable>enable</Nullable>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="{Path.Combine(x.Repository, "src", "FluentGwt", "FluentGwt.csproj")}" />
					</ItemGroup>
				</Project>
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(tests, "Probe.cs"), """
				using FluentGwt;

				[assembly: CancelledRunner]

				[AttributeUsage(AttributeTargets.Assembly)]
				public sealed class CancelledRunnerAttribute : TestRunnerAttribute
				{
					public override CancellationToken CancellationToken => new(canceled: true);

					public override string? TestIdentity => "probe";

					public override Action<string>? Output => null;
				}

				public sealed class ProbeFixture : ServiceFixture;

				public static class Probe
				{
					public static bool SeesTheRunner() => new ProbeFixture().Cancellation.IsCancellationRequested;
				}
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Host.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<OutputType>Exe</OutputType>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="{Path.Combine(tests, "Tests.csproj")}" />
					</ItemGroup>
				</Project>
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Program.cs"), """Console.WriteLine($"RUNNER={Probe.SeesTheRunner()}");""", cancellationToken);
		});

	public static When<Fixture, string> WhenBuildingAndRunning(this Given<Fixture> given, string properties = "")
		=> given.When((x, cancellationToken) => x.Dotnet(x.Sample, $"run {properties}", cancellationToken));

	public static Given<Fixture> GivenHostDiscoveringATestAssemblyInItsOwnProcess(this Fixture fixture)
		=> fixture.Given(async (x, cancellationToken) =>
		{
			var root = x.Scratch();
			var tests = Path.Combine(root, "Tests");
			var xunit = Path.Combine(x.Repository, "src", "FluentGwt.Xunit");
			x.Sample = Path.Combine(root, "Host");
			Directory.CreateDirectory(tests);
			Directory.CreateDirectory(x.Sample);
			await File.WriteAllTextAsync(Path.Combine(tests, "Tests.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
						<Nullable>enable</Nullable>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="{Path.Combine(xunit, "FluentGwt.Xunit.csproj")}" />
					</ItemGroup>
					<Import Project="{Path.Combine(xunit, "buildTransitive", "FluentGwt.Xunit.targets")}" />
				</Project>
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(tests, "GatedTests.cs"), """
				using FluentGwt;

				public sealed class GatedTests
				{
					[IntegrationFact(IntegrationJustification.NetworkIo, "Probes the gate")]
					public void Gated() { }
				}
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Host.csproj"), $"""
				<Project Sdk="Microsoft.NET.Sdk">
					<PropertyGroup>
						<OutputType>Exe</OutputType>
						<TargetFramework>net10.0</TargetFramework>
						<ImplicitUsings>enable</ImplicitUsings>
						<Nullable>enable</Nullable>
					</PropertyGroup>
					<ItemGroup>
						<ProjectReference Include="{Path.Combine(tests, "Tests.csproj")}" />
					</ItemGroup>
				</Project>
				""", cancellationToken);
			await File.WriteAllTextAsync(Path.Combine(x.Sample, "Program.cs"), """
				using Xunit.Sdk;
				using Xunit.v3;

				Xunit.TestContext.SetForInitialization(null, diagnosticMessages: false, internalDiagnosticMessages: false);
				var skip = "NOT DISCOVERED";
				await new XunitTestFramework().GetDiscoverer(typeof(GatedTests).Assembly).Find(testCase =>
				{
					skip = testCase.SkipReason ?? "NONE";
					return new ValueTask<bool>(true);
				}, new Options());
				Console.WriteLine($"SKIP={skip}");

				internal sealed class Options : ITestFrameworkDiscoveryOptions
				{
					private readonly Dictionary<string, object?> _values = [];

					public TValue? GetValue<TValue>(string name) => _values.TryGetValue(name, out var value) ? (TValue?)value : default;

					public void SetValue<TValue>(string name, TValue value) => _values[name] = value;

					public string ToJson() => "{}";
				}
				""", cancellationToken);
		});
}
