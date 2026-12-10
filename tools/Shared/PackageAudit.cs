using System.Text.Json;

internal static class PackageAudit
{
    internal static void Validate(string json)
    {
        using var report = JsonDocument.Parse(json);
        var root = report.RootElement;
        if (root.GetProperty("version").GetInt32() != 1
            || root.GetProperty("sources").GetArrayLength() == 0
            || root.GetProperty("projects").GetArrayLength() == 0)
            throw new InvalidDataException("NuGet audit returned an unsupported or empty report.");
        if (root.TryGetProperty("problems", out var problems) && problems.GetArrayLength() > 0)
            throw new InvalidDataException("NuGet audit reported problems: " + problems.GetRawText());
        foreach (var project in root.GetProperty("projects").EnumerateArray())
        {
            if (!project.TryGetProperty("frameworks", out var frameworks)) continue;
            foreach (var framework in frameworks.EnumerateArray())
                foreach (string kind in new[] { "topLevelPackages", "transitivePackages" })
                    if (framework.TryGetProperty(kind, out var packages))
                        foreach (var package in packages.EnumerateArray())
                        {
                            if (package.TryGetProperty("vulnerabilities", out var vulnerabilities) && vulnerabilities.GetArrayLength() > 0)
                                throw new InvalidDataException($"Vulnerable dependency in {project.GetProperty("path").GetString()}: {package.GetProperty("id").GetString()} {package.GetProperty("resolvedVersion").GetString()}.");
                            if (package.TryGetProperty("deprecationReasons", out var reasons) && reasons.EnumerateArray().Any(reason => reason.GetString() == "CriticalBugs"))
                                throw new InvalidDataException($"Dependency deprecated for critical bugs in {project.GetProperty("path").GetString()}: {package.GetProperty("id").GetString()} {package.GetProperty("resolvedVersion").GetString()}.");
                        }
        }
    }
}
