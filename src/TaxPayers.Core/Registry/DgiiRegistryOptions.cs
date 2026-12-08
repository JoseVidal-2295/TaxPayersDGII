using System.ComponentModel.DataAnnotations;

namespace TaxPayers.Core.Registry;

public sealed class DgiiRegistryOptions
{
    public const string SectionName = "DgiiRegistry";

    /// <summary>
    /// Local copy of DGII_RNC.TXT. When it exists it is used instead of downloading the file.
    /// </summary>
    public string? FilePath { get; set; }

    /// <summary>
    /// Address of the zip file published by the DGII.
    /// </summary>
    public Uri? DownloadUrl { get; set; }

    [Range(typeof(TimeSpan), "00:05:00", "7.00:00:00")]
    public TimeSpan RefreshInterval { get; set; } = TimeSpan.FromHours(24);
}
