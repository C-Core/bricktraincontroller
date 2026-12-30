using System;
using System.IO;
using System.Threading.Tasks;
using BrickTrainController.Core;
using FluentAssertions;
using Xunit;

namespace BrickController2.Tests.TrainConfiguration;

public sealed class TrainConfigurationStoreTests : IDisposable
{
    private const string Json = """
        {"id":"train-1","name":"Original","devices":[{"id":"hub","type":"PoweredUp","address":"abc"}],"drive":[{"device":"hub","output":"A"}]}
        """;
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "BrickTrainControllerTests", Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task Import_ValidThenUpdated_PersistsOneTrain()
    {
        // Arrange
        var store = new TrainConfigurationStore(_directory);
        var cancellationToken = TestContext.Current.CancellationToken;
        await store.ImportAsync(Json, cancellationToken);

        // Act
        await store.ImportAsync(Json.Replace("Original", "Updated"), cancellationToken);
        var result = await new TrainConfigurationStore(_directory).LoadAsync(cancellationToken);

        // Assert
        result.Errors.Should().BeEmpty();
        result.Trains.Should().ContainSingle().Which.Configuration.Name.Should().Be("Updated");
        Directory.GetFiles(_directory).Should().ContainSingle();
    }

    [Fact]
    public async Task Import_DifferentTrainIds_PersistsBoth()
    {
        // Arrange
        var store = new TrainConfigurationStore(_directory);
        var cancellationToken = TestContext.Current.CancellationToken;
        await store.ImportAsync(Json, cancellationToken);

        // Act
        await store.ImportAsync(Json.Replace("train-1", "train-2"), cancellationToken);
        var result = await store.LoadAsync(cancellationToken);

        // Assert
        result.Errors.Should().BeEmpty();
        result.Trains.Should().HaveCount(2);
    }

    [Fact]
    public async Task Import_InvalidUpdate_PreservesExistingFile()
    {
        // Arrange
        var store = new TrainConfigurationStore(_directory);
        var cancellationToken = TestContext.Current.CancellationToken;
        await store.ImportAsync(Json, cancellationToken);

        // Act
        var act = () => store.ImportAsync("{\"id\":\"train-1\"}", cancellationToken);

        // Assert
        await act.Should().ThrowAsync<TrainConfigurationException>();
        var result = await store.LoadAsync(cancellationToken);
        result.Trains.Should().ContainSingle().Which.Configuration.Name.Should().Be("Original");
    }

    [Fact]
    public async Task Load_InvalidStoredFile_ReportsErrorAndKeepsValidTrains()
    {
        // Arrange
        var store = new TrainConfigurationStore(_directory);
        var cancellationToken = TestContext.Current.CancellationToken;
        await store.ImportAsync(Json, cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(_directory, "broken.json"), "{", cancellationToken);

        // Act
        var result = await store.LoadAsync(cancellationToken);

        // Assert
        result.Trains.Should().ContainSingle();
        result.Errors.Should().ContainSingle().Which.FilePath.Should().EndWith("broken.json");
        var act = () => store.ImportAsync(Json, cancellationToken);
        await act.Should().ThrowAsync<TrainConfigurationException>();
    }

    [Fact]
    public async Task Load_DuplicateTrainIds_ReportsBothAndDoesNotLoadEither()
    {
        // Arrange
        var store = new TrainConfigurationStore(_directory);
        var cancellationToken = TestContext.Current.CancellationToken;
        await store.ImportAsync(Json, cancellationToken);
        await File.WriteAllTextAsync(Path.Combine(_directory, "duplicate.json"), Json, cancellationToken);

        // Act
        var result = await store.LoadAsync(cancellationToken);

        // Assert
        result.Trains.Should().BeEmpty();
        result.Errors.Should().HaveCount(2);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}
