using Microsoft.VisualStudio.TestTools.UnitTesting;

[TestClass]
public sealed class PackageAuditTests
{
    [TestMethod]
    public void CompletedAuditWithoutVulnerabilitiesPasses()
    {
        PackageAudit.Validate("""{"version":1,"sources":["https://api.nuget.org/v3/index.json"],"projects":[{"path":"clean.csproj"}]}""");
    }

    [TestMethod]
    [DataRow("topLevelPackages")]
    [DataRow("transitivePackages")]
    public void SuccessfulCliReportStillRejectsDirectAndTransitiveVulnerabilities(string kind)
    {
        string json = $$"""
            {"version":1,"sources":["https://api.nuget.org/v3/index.json"],"projects":[{"path":"consumer.csproj","frameworks":[{"framework":"net10.0",
            "{{kind}}":[{"id":"Microsoft.Bcl.Cryptography","resolvedVersion":"10.0.2","vulnerabilities":[{"severity":"High"}]}]}]}]}
            """;
        var error = Assert.Throws<InvalidDataException>(() => PackageAudit.Validate(json));
        StringAssert.Contains(error.Message, "consumer.csproj");
        StringAssert.Contains(error.Message, "Microsoft.Bcl.Cryptography 10.0.2");
    }

    [TestMethod]
    [DataRow("topLevelPackages")]
    [DataRow("transitivePackages")]
    public void CriticalDeprecationsAreRejectedEvenWithoutVulnerabilityAdvisories(string kind)
    {
        string json = $$"""
            {"version":1,"sources":["nuget.org"],"projects":[{"path":"consumer.csproj","frameworks":[{"framework":"net10.0",
            "{{kind}}":[{"id":"ITfoxtec.Identity.Saml2","resolvedVersion":"4.21.1","deprecationReasons":["CriticalBugs"]}]}]}]}
            """;
        var error = Assert.Throws<InvalidDataException>(() => PackageAudit.Validate(json));
        StringAssert.Contains(error.Message, "ITfoxtec.Identity.Saml2 4.21.1");
    }

    [TestMethod]
    public void NonCriticalDeprecationsDoNotFailTheSecurityGate()
    {
        PackageAudit.Validate("""{"version":1,"sources":["nuget.org"],"projects":[{"path":"consumer.csproj","frameworks":[{"framework":"net10.0","transitivePackages":[{"id":"old-helper","resolvedVersion":"1.0.0","deprecationReasons":["Legacy","Other"]}]}]}]}""");
    }

    [TestMethod]
    [DataRow("""{"version":1,"sources":[],"projects":[{"path":"consumer.csproj"}]}""")]
    [DataRow("""{"version":1,"sources":["nuget.org"],"projects":[]}""")]
    [DataRow("""{"version":2,"sources":["nuget.org"],"projects":[{"path":"consumer.csproj"}]}""")]
    [DataRow("""{"version":1,"sources":["nuget.org"],"projects":[{"path":"consumer.csproj"}],"problems":[{"severity":"error","text":"Source unavailable"}]}""")]
    public void IncompleteOrFailedAuditsCannotPassAsClean(string json)
    {
        Assert.Throws<InvalidDataException>(() => PackageAudit.Validate(json));
    }
}
