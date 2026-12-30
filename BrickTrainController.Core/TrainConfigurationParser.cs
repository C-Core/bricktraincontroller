using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace BrickTrainController.Core;

public sealed class TrainConfigurationException(string message) : Exception(message);

public static class TrainConfigurationParser
{
    public static TrainConfiguration Parse(string json)
    {
        var train = JsonSerializer.Deserialize(json, TrainJsonContext.Default.TrainConfiguration)
            ?? throw new TrainConfigurationException(TrainConfigurationMessages.RequiredTrain);

        Require(train.Id, TrainConfigurationMessages.RequiredId);
        Require(train.Name, TrainConfigurationMessages.RequiredName);
        if (train.Devices is not { Count: > 0 })
            throw new TrainConfigurationException(TrainConfigurationMessages.RequiredDevices);
        if (train.Drive is not { Count: > 0 })
            throw new TrainConfigurationException(TrainConfigurationMessages.RequiredDrive);

        var deviceIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var device in train.Devices)
        {
            if (device is null)
                throw new TrainConfigurationException(TrainConfigurationMessages.InvalidDevice);
            Require(device.Id, TrainConfigurationMessages.RequiredDeviceId);
            Require(device.Type, TrainConfigurationMessages.RequiredDeviceType);
            Require(device.Address, TrainConfigurationMessages.RequiredDeviceAddress);
            if (!deviceIds.Add(device.Id))
                throw new TrainConfigurationException(string.Format(TrainConfigurationMessages.DuplicateDevice, device.Id));
        }

        var outputs = new HashSet<(string Device, string Output)>();
        foreach (var output in train.Drive.Concat(train.Lights ?? []))
        {
            if (output is null)
                throw new TrainConfigurationException(TrainConfigurationMessages.InvalidOutput);
            Require(output.Device, TrainConfigurationMessages.RequiredOutputDevice);
            Require(output.Output, TrainConfigurationMessages.RequiredOutputName);
            if (!deviceIds.Contains(output.Device))
                throw new TrainConfigurationException(string.Format(TrainConfigurationMessages.UnknownDevice, output.Device));
            if (!outputs.Add((output.Device, output.Output)))
                throw new TrainConfigurationException(string.Format(TrainConfigurationMessages.DuplicateOutput, output.Device, output.Output));
        }

        return train;
    }

    private static void Require([NotNull] string? value, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new TrainConfigurationException(message);
    }
}
