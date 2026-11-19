using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input) {
 var load=input.GetProperty("loadNewtons").GetDecimal();var count=input.GetProperty("supportingSegments").GetInt32();var efficiency=input.GetProperty("efficiency").GetDecimal();var lift=input.GetProperty("liftMeters").GetDecimal();
 if(load<0||count<1||efficiency<=0||efficiency>1||lift<0)throw new ArgumentException("Invalid load, segment count, efficiency, or distance");
 var force=load/count/efficiency;var travel=count*lift;
 return new{pullNewtons=Math.Round(force,6),ropeTravelMeters=travel,inputJoules=Math.Round(force*travel,6),outputJoules=load*lift};
}
