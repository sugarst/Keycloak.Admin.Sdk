#!/usr/bin/env -S dotnet --
#:property TargetFramework=net10.0
#:property PublishAot=false
#:include Shared/ScriptSupport.cs
#:include Shared/TargetBaseline.cs
#:include Shared/PackageAudit.cs

using System.IO.Compression;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Xml.Linq;

return await ScriptHost.ExecuteAsync(args,
    "dotnet run --file tools/Verify.cs -- [--skip-native-publish | --native-container]", ["--skip-native-publish", "--native-container"], async ct =>
{
    string root = ScriptHost.RepositoryRoot();
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-Baseline.cs"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-Baseline.cs", "--", "--self-test"], ct);
    if (!File.Exists(Path.Combine(TargetBaseline.Load(root).Source(root), "common/src/main/java/org/keycloak/common/Profile.java")))
        await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Update-Contracts.cs", "--", "--source-only"], ct);
    if (args.Length > 1) throw new ArgumentException("Choose only one native verification option.");
    var legacyYaml = ScriptHost.RepositoryFiles(root).Where(file => Path.GetExtension(file).Equals(".yml", StringComparison.OrdinalIgnoreCase)).ToArray();
    if (legacyYaml.Length != 0)
        throw new InvalidDataException("Use .yaml for repository YAML files:\n" + string.Join('\n', legacyYaml.Select(file => Path.GetRelativePath(root, file))));
    // Stable output paths retain MSBuild's incremental results. No apphost is needed for these
    // compile checks, which also avoids overwriting a running script's apphost on Windows.
    string toolsOutput = "artifacts/tool-check";
    foreach (string script in new[] { "Release.cs", "Upgrade.cs", "Test-Workflow.cs", "Generate-ValidationList.cs", "Test-Integration.cs", "Update-Contracts.cs", "Update-Verification.cs", "Audit-Contracts.cs", "Generate-TestMatrix.cs", "Check-Coverage.cs", "Generate-LiveRoutes.cs", "Check-AdminRoutes.cs", "Check-FullAcceptance.cs", "Test-AcceptanceGate.cs", "Test-AllAdminRoutes.cs", "Generate-CapabilityCatalog.cs", "Test-Feature.cs", "Check-FeatureAcceptance.cs", "Test-SupportedFeatures.cs", "Generate-PlatformMatrix.cs", "Generate-FeatureCatalog.cs", "Check-ProtocolCoverage.cs", "Check-ModuleCoverage.cs", "Test-ApplicationProtocols.cs", "Check-ApplicationProtocols.cs" })
        await ScriptHost.RunCheckedAsync(root, "dotnet", ["build", "tools/" + script, "-p:UseAppHost=false", "-o", toolsOutput + "/" + Path.GetFileNameWithoutExtension(script)], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["build", "local/keycloak/Service.cs", "-p:UseAppHost=false", "-o", toolsOutput + "/Service"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["build", "Keycloak.Admin.Sdk.slnx", "-c", "Release"], ct);
    await CheckPackageAuditAsync(root, "Keycloak.Admin.Sdk.slnx", ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Generate-TestMatrix.cs", "--", "--check"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Generate-LiveRoutes.cs", "--", "--check"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-AdminRoutes.cs"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Generate-CapabilityCatalog.cs", "--", "--check"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Generate-PlatformMatrix.cs", "--", "--check"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Generate-FeatureCatalog.cs", "--", "--check"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-Coverage.cs", "--", "--self-test"], ct);
    // A fresh directory makes stale TRX/coverage evidence impossible to reuse accidentally.
    string testResults = "artifacts/test-results/verify-" + Guid.NewGuid().ToString("N");
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["test", "tests/Keycloak.Admin.Sdk.Tests", "-c", "Release", "--no-build",
        "--logger", "trx;LogFileName=contracts.trx", "--results-directory", testResults, "--collect", "XPlat Code Coverage"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-Coverage.cs", "--", "--results=" + testResults], ct);
    await File.WriteAllTextAsync(Path.Combine(root, "artifacts/test-results/latest.txt"), testResults, ct);
    string protocolResults = testResults + "/protocols";
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["test", "tests/Keycloak.Admin.Sdk.Protocols.Tests", "-c", "Release", "--no-build",
        "--logger", "trx;LogFileName=protocols.trx", "--results-directory", protocolResults, "--collect", "XPlat Code Coverage"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-ProtocolCoverage.cs", "--", "--results=" + protocolResults], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["test", "tests/Keycloak.Admin.Sdk.Hosting.Tests", "-c", "Release", "--no-build",
        "--logger", "trx;LogFileName=hosting.trx", "--results-directory", testResults + "/hosting", "--collect", "XPlat Code Coverage"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-ModuleCoverage.cs", "--", "--module=hosting", "--results=" + testResults + "/hosting"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["test", "tests/Keycloak.Admin.Sdk.Platform.Tests", "-c", "Release", "--no-build",
        "--logger", "trx;LogFileName=platform.trx", "--results-directory", testResults + "/platform", "--collect", "XPlat Code Coverage"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--file", "tools/Check-ModuleCoverage.cs", "--", "--module=platform", "--results=" + testResults + "/platform"], ct);
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["test", "tests/Keycloak.Admin.Sdk.Engineering.Tests", "-c", "Release", "--no-build",
        "--logger", "trx;LogFileName=engineering.trx", "--results-directory", testResults + "/engineering"], ct);
    var target = TargetBaseline.Load(root);
    string feed = Path.Combine(root, "artifacts", "packages", target.PackageVersion);
    var dependencies = new Dictionary<string, string[]>
    {
        ["Keycloak.Admin.Sdk"] = ["Microsoft.Extensions.Http", "Microsoft.Extensions.Http.Resilience"],
        ["Keycloak.Admin.Sdk.Platform"] = ["Keycloak.Admin.Sdk.Protocols", "Microsoft.FeatureManagement", "Microsoft.FeatureManagement.Telemetry.ApplicationInsights"],
        ["Keycloak.Admin.Sdk.Protocols"] = ["Keycloak.Admin.Sdk", "Microsoft.IdentityModel.JsonWebTokens", "Microsoft.Bcl.Cryptography", "System.Security.Cryptography.Cose"],
        ["Keycloak.Admin.Sdk.Hosting"] = ["Keycloak.Admin.Sdk.Protocols", "ITfoxtec.Identity.Saml2", "Microsoft.IdentityModel.Protocols.OpenIdConnect", "Microsoft.IdentityModel.Tokens.Saml", "System.Security.Cryptography.Pkcs", "System.Security.Cryptography.Xml", "Microsoft.AspNetCore.Authentication.OpenIdConnect", "Microsoft.AspNetCore.Authentication.JwtBearer"]
    };
    foreach (var (id, expected) in dependencies)
    {
        await ScriptHost.RunCheckedAsync(root, "dotnet", ["pack", "src/" + id, "-c", "Release", "--no-build", "-o", feed], ct);
        using var package = ZipFile.OpenRead(Path.Combine(feed, $"{id}.{target.PackageVersion}.nupkg"));
        await using var content = package.Entries.Single(e => e.FullName.EndsWith(".nuspec", StringComparison.Ordinal)).Open();
        var manifest = await XDocument.LoadAsync(content, LoadOptions.None, ct);
        string notes = (await File.ReadAllTextAsync(Path.Combine(root, "src/Branding/RELEASE-NOTES.txt"), ct)).Replace("\r\n", "\n", StringComparison.Ordinal).Trim();
        if (!notes.StartsWith("Keycloak Admin SDK " + target.PackageVersion + "\n", StringComparison.Ordinal)
            || !notes.Contains("中文", StringComparison.Ordinal) || !notes.Contains("English", StringComparison.Ordinal) || notes.Length > 35_000
            || manifest.Descendants().SingleOrDefault(e => e.Name.LocalName == "releaseNotes")?.Value.Replace("\r\n", "\n", StringComparison.Ordinal).Trim() != notes)
            throw new InvalidDataException($"Missing or stale bilingual release notes in {id}.");
        using var notesReader = new StreamReader((package.GetEntry("RELEASE-NOTES.txt") ?? throw new InvalidDataException($"Missing release notes file in {id}.")).Open());
        if ((await notesReader.ReadToEndAsync(ct)).Replace("\r\n", "\n", StringComparison.Ordinal).Trim() != notes)
            throw new InvalidDataException($"Packaged release notes differ from the NuGet metadata in {id}.");
        if (manifest.Descendants().SingleOrDefault(e => e.Name.LocalName == "icon")?.Value != "keycloak-admin-sdk-icon.png")
            throw new InvalidDataException($"Missing shared package icon metadata in {id}.");
        await using var iconStream = (package.GetEntry("keycloak-admin-sdk-icon.png") ?? throw new InvalidDataException($"Missing package icon in {id}.")).Open();
        using var iconContent = new MemoryStream(); await iconStream.CopyToAsync(iconContent, ct);
        byte[] icon = iconContent.ToArray();
        byte[] expectedIcon = await File.ReadAllBytesAsync(Path.Combine(root, "src/Branding/icons/keycloak-admin-sdk-icon.png"), ct);
        if (icon.Length is < 24 or > 1_048_576 || !icon.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })
            || BinaryPrimitives.ReadInt32BigEndian(icon.AsSpan(16, 4)) != BinaryPrimitives.ReadInt32BigEndian(expectedIcon.AsSpan(16, 4))
            || BinaryPrimitives.ReadInt32BigEndian(icon.AsSpan(20, 4)) != BinaryPrimitives.ReadInt32BigEndian(expectedIcon.AsSpan(20, 4))
            || !icon.SequenceEqual(expectedIcon))
            throw new InvalidDataException($"Invalid or mismatched project PNG package icon in {id}.");
        Console.WriteLine("PASS shared package icon and bilingual release notes: " + id);
        var actual = manifest.Descendants().Where(e => e.Name.LocalName == "dependency").Select(e => (string)e.Attribute("id")!);
        if (!expected.ToHashSet(StringComparer.OrdinalIgnoreCase).SetEquals(actual))
            throw new InvalidDataException($"Unexpected dependencies in {id}: {string.Join(", ", actual)}");
        (string Dependency, string Version)[] versions = id switch
        {
            "Keycloak.Admin.Sdk" => [("Microsoft.Extensions.Http", "10.0.16"), ("Microsoft.Extensions.Http.Resilience", "10.11.1")],
            "Keycloak.Admin.Sdk.Protocols" => [("Microsoft.IdentityModel.JsonWebTokens", "8.25.0"), ("Microsoft.Bcl.Cryptography", "10.0.16"), ("System.Security.Cryptography.Cose", "10.0.16")],
            "Keycloak.Admin.Sdk.Hosting" => [("ITfoxtec.Identity.Saml2", "4.23.1"), ("Microsoft.IdentityModel.Protocols.OpenIdConnect", "8.25.0"), ("Microsoft.IdentityModel.Tokens.Saml", "8.25.0"),
                ("System.Security.Cryptography.Pkcs", "10.0.16"), ("System.Security.Cryptography.Xml", "10.0.16"),
                ("Microsoft.AspNetCore.Authentication.OpenIdConnect", "10.0.16"), ("Microsoft.AspNetCore.Authentication.JwtBearer", "10.0.16")],
            _ => []
        };
        foreach (var (dependency, version) in versions)
            if (manifest.Descendants().Single(e => e.Name.LocalName == "dependency" && (string?)e.Attribute("id") == dependency).Attribute("version")!.Value != version)
                throw new InvalidDataException($"Unexpected dependency version for {dependency}.");
    }
    if (Directory.GetFiles(feed, "*.nupkg").Length != dependencies.Count)
        throw new InvalidDataException($"Expected exactly {dependencies.Count} SDK packages in {feed}.");
    await ScriptHost.RunCheckedAsync(root, "dotnet", ["run", "--project", "tests/Keycloak.Admin.Sdk.Hosting.Tests/PackageSmoke", "-c", "Release", "-p:SdkPackageFeed=" + feed,
        "-p:RestorePackagesPath=" + Path.Combine(root, testResults, "hosting-package-cache")], ct, environment: new Dictionary<string, string?> { ["SdkPackageFeed"] = feed });
    await CheckPackageAuditAsync(root, "tests/Keycloak.Admin.Sdk.Hosting.Tests/PackageSmoke/PackageSmoke.csproj", ct, feed);
    if (args.Contains("--native-container"))
        await ScriptHost.RunCheckedAsync(root, "docker", ["build", .. target.DockerBuildArgs, "--build-context", "sdkpackages=" + feed, "-f", "tests/Keycloak.Admin.Sdk.AotSmoke/Dockerfile", "--target", "export",
            "--output", "type=local,dest=artifacts/aot/linux-musl-x64", "."], ct);
    else if (!args.Contains("--skip-native-publish"))
    {
        string rid = RuntimeInformation.RuntimeIdentifier;
        string output = "artifacts/aot/" + rid;
        await ScriptHost.RunCheckedAsync(root, "dotnet", ["publish", "tests/Keycloak.Admin.Sdk.AotSmoke", "-c", "Release", "-r", rid, "-p:SdkPackageFeed=" + feed, "-p:RestorePackagesPath=" + Path.Combine(root, testResults, "packages"), "-o", output], ct, environment: new Dictionary<string, string?> { ["SdkPackageFeed"] = feed });
        string executable = Path.Combine(root, output, "Keycloak.Admin.Sdk.AotSmoke" + (OperatingSystem.IsWindows() ? ".exe" : ""));
        await ScriptHost.RunCheckedAsync(root, executable, [], ct);
    }
});

static async Task CheckPackageAuditAsync(string root, string project, CancellationToken ct, string? packageFeed = null)
{
    // The CLI can exit successfully while reporting vulnerabilities; inspect its structured report.
    // Evaluate the consumer with the same package/project-reference mode used for its restore.
    var environment = packageFeed is null ? null : new Dictionary<string, string?> { ["SdkPackageFeed"] = packageFeed };
    foreach (string audit in new[] { "--vulnerable", "--deprecated" })
    {
        var result = await ScriptHost.RunAsync(root, "dotnet", ["package", "list", "--project", project,
            audit, "--include-transitive", "--no-restore", "--format", "json", "--output-version", "1"], ct, capture: true, environment: environment);
        if (result.ExitCode != 0 || !string.IsNullOrWhiteSpace(result.StandardError))
            throw new InvalidDataException("NuGet audit did not complete cleanly: " + result.StandardOutput + result.StandardError);
        PackageAudit.Validate(result.StandardOutput);
        Console.WriteLine($"PASS NuGet {audit} audit (direct and transitive; critical deprecations rejected): {project}");
    }
}
