namespace Sibers.ProjectManager.Logic.Common;

internal static class StringUtils
{
    public static string TrimToEmpty(string? value) => value?.Trim() ?? string.Empty;
    public static string? TrimToNull(string? value)
    {
        var trimmed = value?.Trim();
        return string.IsNullOrWhiteSpace(trimmed) ? null : trimmed;
    }
}

