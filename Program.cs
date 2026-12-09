using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    decimal load = input.GetProperty("loadNewtons").GetDecimal();
    int count = input.GetProperty("supportingSegments").GetInt32();
    decimal efficiency = input.GetProperty("efficiency").GetDecimal();
    decimal lift = input.GetProperty("liftMeters").GetDecimal();
    if (load < 0 || count < 1 || efficiency <= 0 || efficiency > 1 || lift < 0)
        throw new ArgumentException("Invalid load, segment count, efficiency, or distance");
    decimal force = load <= decimal.MaxValue * efficiency ? load / efficiency / count : load / count / efficiency;
    decimal pullNewtons = Math.Round(force, 6);
    decimal ropeTravelMeters = count * lift;
    decimal outputJoules = load * lift;
    // Divide the smaller factor first when the product is small enough to lose decimal digits.
    decimal inputWork = outputJoules < 1 && efficiency < 1
        ? Math.Min(load, lift) / efficiency * Math.Max(load, lift)
        : outputJoules / efficiency;
    decimal inputJoules = Math.Round(inputWork, 6);
    if (input.TryGetProperty("ropeBudgetMeters", out var budget))
    {
        decimal ropeBudgetMeters = budget.GetDecimal();
        if (ropeBudgetMeters < 0) throw new ArgumentException("Rope budget must be nonnegative");
        return new { pullNewtons, ropeTravelMeters, inputJoules, outputJoules, ropeBudgetMeters,
                     maximumLiftMeters = ropeBudgetMeters / count, ropeBudgetSufficient = ropeTravelMeters <= ropeBudgetMeters };
    }
    return new { pullNewtons, ropeTravelMeters, inputJoules, outputJoules };
}
