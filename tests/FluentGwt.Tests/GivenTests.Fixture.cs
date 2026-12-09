namespace FluentGwt.Tests;

public sealed partial class GivenTests
{
	private Fixture Context { get; } = new();

	internal sealed class Fixture
	{
		public Subject Subject { get; } = new();
		public Part First { get; } = new();
		public int Value { get; } = 42;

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
