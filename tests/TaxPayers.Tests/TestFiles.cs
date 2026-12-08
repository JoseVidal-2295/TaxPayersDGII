namespace TaxPayers.Tests;

internal static class TestFiles
{
    public static string SampleRegistry { get; } =
        Path.Combine(AppContext.BaseDirectory, "TestData", "DGII_RNC_sample.txt");
}
