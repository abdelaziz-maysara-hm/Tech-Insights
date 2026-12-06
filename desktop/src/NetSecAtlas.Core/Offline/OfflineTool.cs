namespace NetSecAtlas.Core;

public enum OfflineInput { Text, File, Directory }

/// <summary>One distinct, local utility and a deterministic sample, shared by the Windows app and its tests.</summary>
public sealed record OfflineTool(string Id, string TitleEn, string TitleAr, string InputEn, string InputAr,
    string Sample, string Expected, Func<string, string> Transform)
{
    public OfflineInput InputKind { get; init; }
    public Func<string>? ExampleAction { get; init; }

    public string Run(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) throw new FormatException("Enter a value first.");
        if (input.Length > 1_000_000) throw new FormatException("Input is limited to 1,000,000 characters.");
        var output = Transform(input);
        if (output.Length > 300_000) throw new FormatException("The result is too large. Use a smaller input.");
        return output;
    }

    public string RunExample() => ExampleAction is null ? Run(Sample) : ExampleAction();
}

public static class OfflineCatalog
{
    public static IReadOnlyList<OfflineTool> Network => NetworkTools.Items;
    public static IReadOnlyList<OfflineTool> Data => DataTools.Items;
    public static IReadOnlyList<OfflineTool> Operations => OperationsTools.Items;
    public static IReadOnlyList<OfflineTool> LocalFiles => LocalFileTools.Items;
    public static IReadOnlyList<OfflineTool> All { get; } = Array.AsReadOnly(
        Network.Concat(Data).Concat(Operations).Concat(LocalFiles).ToArray());
}
