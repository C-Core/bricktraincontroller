using System.Resources;

namespace BrickTrainController.Core;

internal static class TrainConfigurationMessages
{
    private static readonly ResourceManager Resources = new("BrickTrainController.Core.TrainConfigurationMessages", typeof(TrainConfigurationMessages).Assembly);
    private static string Get(string name) => Resources.GetString(name) ?? throw new MissingManifestResourceException(name);

    public static string RequiredTrain => Get(nameof(RequiredTrain));
    public static string RequiredId => Get(nameof(RequiredId));
    public static string RequiredName => Get(nameof(RequiredName));
    public static string RequiredDevices => Get(nameof(RequiredDevices));
    public static string RequiredDrive => Get(nameof(RequiredDrive));
    public static string InvalidDevice => Get(nameof(InvalidDevice));
    public static string RequiredDeviceId => Get(nameof(RequiredDeviceId));
    public static string RequiredDeviceType => Get(nameof(RequiredDeviceType));
    public static string RequiredDeviceAddress => Get(nameof(RequiredDeviceAddress));
    public static string DuplicateDevice => Get(nameof(DuplicateDevice));
    public static string InvalidOutput => Get(nameof(InvalidOutput));
    public static string RequiredOutputDevice => Get(nameof(RequiredOutputDevice));
    public static string RequiredOutputName => Get(nameof(RequiredOutputName));
    public static string UnknownDevice => Get(nameof(UnknownDevice));
    public static string DuplicateOutput => Get(nameof(DuplicateOutput));
    public static string DuplicateTrain => Get(nameof(DuplicateTrain));
    public static string ResolveErrors => Get(nameof(ResolveErrors));
}
