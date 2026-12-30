using System.Text.Json;

namespace BrickTrainController.Core;

public sealed record StoredTrain(string FilePath, TrainConfiguration Configuration);
public sealed record TrainLoadError(string FilePath, string Message);
public sealed record TrainLoadResult(IReadOnlyList<StoredTrain> Trains, IReadOnlyList<TrainLoadError> Errors);

public sealed class TrainConfigurationStore(string directory)
{
    public async Task<TrainLoadResult> LoadAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(directory);
        var trains = new List<StoredTrain>();
        var errors = new List<TrainLoadError>();
        foreach (var path in Directory.EnumerateFiles(directory, "*.json").OrderBy(path => path, StringComparer.Ordinal))
        {
            try
            {
                var json = await File.ReadAllTextAsync(path, cancellationToken);
                trains.Add(new StoredTrain(path, TrainConfigurationParser.Parse(json)));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or TrainConfigurationException)
            {
                errors.Add(new TrainLoadError(path, ex.Message));
            }
        }

        foreach (var group in trains.GroupBy(train => train.Configuration.Id, StringComparer.Ordinal).Where(group => group.Count() > 1).ToList())
        {
            foreach (var train in group.ToList())
            {
                errors.Add(new TrainLoadError(train.FilePath, string.Format(TrainConfigurationMessages.DuplicateTrain, group.Key)));
                trains.Remove(train);
            }
        }

        return new TrainLoadResult(trains, errors);
    }

    public async Task ImportAsync(string json, CancellationToken cancellationToken = default)
    {
        var train = TrainConfigurationParser.Parse(json);
        var current = await LoadAsync(cancellationToken);
        // A broken stored file could contain this ID; do not silently create or overwrite another copy.
        if (current.Errors.Count > 0)
            throw new TrainConfigurationException(TrainConfigurationMessages.ResolveErrors);

        var existing = current.Trains.SingleOrDefault(item => string.Equals(item.Configuration.Id, train.Id, StringComparison.Ordinal));
        var destination = existing?.FilePath ?? Path.Combine(directory, $"{Guid.NewGuid():N}.json");
        var temporary = Path.Combine(directory, $"{Guid.NewGuid():N}.tmp");
        try
        {
            await File.WriteAllTextAsync(temporary, json, cancellationToken);
            File.Move(temporary, destination, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporary))
                File.Delete(temporary);
        }
    }
}
