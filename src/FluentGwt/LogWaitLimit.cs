using System.Globalization;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Testing;

namespace FluentGwt;

internal static class LogWaitLimit
{
	public const string Key = "FluentGwt:LogWaitLimit";

	private static readonly TimeSpan _Default = TimeSpan.FromSeconds(5);

	public static TimeSpan? From(IConfiguration configuration)
	{
		var configured = configuration[Key];
		if (string.IsNullOrWhiteSpace(configured))
			return _Default;
		if (!double.TryParse(configured, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) || seconds < 0)
			throw new InvalidOperationException($"{Key} is a number of seconds, or 0 to wait without a limit, but was '{configured}'.");
		return seconds == 0 ? null : TimeSpan.FromSeconds(seconds);
	}

	public static string Describe(TimeSpan limit, IReadOnlyList<FakeLogRecord> records, int stepBegan)
	{
		var description = new StringBuilder();
		description.Append(CultureInfo.InvariantCulture, $"No log record written in this step matched within {limit.TotalSeconds:0.###}s. ");
		description.Append(CultureInfo.InvariantCulture, $"{Key} sets the wait in seconds; 0 waits without a limit.");
		Append(description, "Written in this step:", records.Skip(stepBegan));
		Append(description, "Written before this step, and not considered:", records.Take(stepBegan));
		return description.ToString();
	}

	private static void Append(StringBuilder description, string heading, IEnumerable<FakeLogRecord> records)
	{
		description.AppendLine().Append(heading);
		var any = false;
		foreach (var record in records)
		{
			description.AppendLine().Append(CultureInfo.InvariantCulture, $"  {record.Level} {record.Category}: {record.Message}");
			any = true;
		}
		if (!any)
			description.Append(" none");
	}
}
