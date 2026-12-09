using System.Reflection;

namespace FluentGwt.Tests;

public sealed partial class GivenTests
{
	internal const string Deprecated = "Covers chain state and untargeted chains until 2.0 removes them";

	private Fixture Context { get; } = new();

	internal sealed class Fixture
	{
		public Subject Subject { get; } = new();
		public object State { get; } = new();
		public Part First { get; } = new();
		public Part Second { get; } = new();
		public string Name { get; } = "state-name";
		public object Key { get; } = new();
		public int Value { get; } = 42;

		public static IReadOnlyList<MemberInfo> ChainStateMembers()
			=> [
				.. typeof(GivenExtensions).GetMethods().Where(x => x.Name == "Given" && IsStateGiven(x.GetParameters())),
				.. typeof(StateHolderExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static),
				.. typeof(Given).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(x => x.Name == "With"),
				.. typeof(Given).GetConstructors(),
				.. typeof(UntargetedGivenExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static),
			];

		private static bool IsStateGiven(ParameterInfo[] parameters)
			=> parameters.Any(x => x.Name == "state")
				|| (parameters.Length == 2 && parameters[1].ParameterType.IsGenericType && parameters[1].ParameterType.GetGenericTypeDefinition() == typeof(FixtureRow<>));
	}

	internal sealed class Subject
	{
		public Part? Part { get; set; }

		public static void Arrange(Subject subject) => subject.Part = new();

		public static ValueTask ArrangeLater(Subject subject)
		{
			subject.Part = new();
			return ValueTask.CompletedTask;
		}

		public static ValueTask ArrangeCancellably(Subject subject, CancellationToken cancellationToken)
		{
			subject.Part = new();
			return ValueTask.CompletedTask;
		}

		public static Part ArrangeAndReturn(Subject subject)
		{
			subject.Part = new();
			return subject.Part;
		}

		public static async Task<Part> ArrangeAndReturnLater(Subject subject)
		{
			await Task.Yield();
			subject.Part = new();
			return subject.Part;
		}

		public static async ValueTask<Part> ArrangeAndReturnLaterAsValueTask(Subject subject)
		{
			await Task.Yield();
			subject.Part = new();
			return subject.Part;
		}

		public static async Task<Part> NewPartLater()
		{
			await Task.Yield();
			return new();
		}

		public static async Task<int> ValueLater(int value)
		{
			await Task.Yield();
			return value;
		}
	}

	internal sealed class Part
	{
		public int? Value { get; set; }
	}
}
