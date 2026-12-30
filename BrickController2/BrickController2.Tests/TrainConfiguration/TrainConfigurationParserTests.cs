using System;
using System.IO;
using System.Text.Json;
using BrickTrainController.Core;
using FluentAssertions;
using Xunit;

namespace BrickController2.Tests.TrainConfiguration;

public class TrainConfigurationParserTests
{
    private const string ValidJson = """
        {"id":"freight", "name":"Freight", "devices":[{"id":"hub", "type":"PoweredUp", "address":"abc"}],
         "drive":[{"device":"hub", "output":"A"}, {"device":"hub", "output":"B", "inverted":true}],
         "lights":[{"device":"hub", "output":"C"}]}
        """;

    [Fact]
    public void Parse_ValidConfiguration_ReadsDevicesAndOutputs()
    {
        // Act
        var train = TrainConfigurationParser.Parse(ValidJson);

        // Assert
        train.Id.Should().Be("freight");
        train.Name.Should().Be("Freight");
        train.Devices.Should().ContainSingle().Which!.Address.Should().Be("abc");
        train.Drive.Should().HaveCount(2);
        train.Drive![0]!.Inverted.Should().BeFalse();
        train.Drive[1]!.Inverted.Should().BeTrue();
        train.Lights.Should().ContainSingle().Which!.Output.Should().Be("C");
    }

    [Fact]
    public void Parse_ExampleFile_LoadsTrain()
    {
        // Arrange
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "example-train.json"));

        // Act
        var train = TrainConfigurationParser.Parse(json);

        // Assert
        train.Id.Should().Be("freight-train");
        train.Drive.Should().HaveCount(2);
        train.Lights.Should().ContainSingle();
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[],\"drive\":[]}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[null],\"drive\":[null]}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[{\"id\":\"h\",\"type\":\"t\",\"address\":\"a\"}],\"drive\":[null]}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[{\"id\":\"h\",\"type\":\"t\",\"address\":\"a\"}],\"drive\":[{\"device\":\"other\",\"output\":\"A\"}]}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[{\"id\":\"h\",\"type\":\"t\",\"address\":\"a\"}],\"drive\":[{\"device\":\"h\",\"output\":\"A\"}],\"lights\":[{\"device\":\"h\",\"output\":\"A\"}]}")]
    [InlineData("{\"id\":\"x\",\"name\":\"x\",\"devices\":[{\"id\":\"h\",\"type\":\"t\",\"address\":\"a\"},{\"id\":\"h\",\"type\":\"t\",\"address\":\"b\"}],\"drive\":[{\"device\":\"h\",\"output\":\"A\"}]}")]
    public void Parse_InvalidConfiguration_ThrowsValidationError(string json)
    {
        // Act
        var act = () => TrainConfigurationParser.Parse(json);

        // Assert
        act.Should().Throw<TrainConfigurationException>();
    }

    [Theory]
    [InlineData("{")]
    [InlineData("{\"id\": 42}")]
    [InlineData("{\"unexpected\": true}")]
    public void Parse_InvalidJsonOrProperties_ThrowsJsonException(string json)
    {
        // Act
        var act = () => TrainConfigurationParser.Parse(json);

        // Assert
        act.Should().Throw<JsonException>();
    }

    [Fact]
    public void Parse_MissingLights_AcceptsConfiguration()
    {
        // Arrange
        const string json = """
            {"id":"freight","name":"Freight","devices":[{"id":"hub","type":"PoweredUp","address":"abc"}],"drive":[{"device":"hub","output":"A"}]}
            """;

        // Act
        var train = TrainConfigurationParser.Parse(json);

        // Assert
        train.Lights.Should().BeNull();
    }
}
