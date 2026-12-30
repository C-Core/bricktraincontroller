using System.Text.Json.Serialization;

namespace BrickTrainController.Core;

public sealed class TrainConfiguration
{
    public string? Id { get; set; }
    public string? Name { get; set; }
    public List<TrainDevice?>? Devices { get; set; }
    public List<TrainOutput?>? Drive { get; set; }
    public List<TrainOutput?>? Lights { get; set; }
}

public sealed class TrainDevice
{
    public string? Id { get; set; }
    public string? Type { get; set; }
    public string? Address { get; set; }
}

public sealed class TrainOutput
{
    public string? Device { get; set; }
    public string? Output { get; set; }
    public bool Inverted { get; set; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)]
[JsonSerializable(typeof(TrainConfiguration))]
internal partial class TrainJsonContext : JsonSerializerContext;
