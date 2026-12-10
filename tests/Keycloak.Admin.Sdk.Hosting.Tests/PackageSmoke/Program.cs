using System.Reflection;
using Keycloak.Admin.Sdk.Platform;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.FeatureManagement;
using Keycloak.Admin.Sdk.Hosting;
using Keycloak.Admin.Sdk.Protocols;

// Intentionally a plain SDK consumer without a direct ASP.NET FrameworkReference.
// Its NuGet graph must retain patched cryptography dependencies rather than depend on consumer-side pruning.
using var http = new HttpClient();
var resource = new KeycloakProtectedResource(new ProtocolTransport(http, new Uri("https://identity.invalid/"), "realm"), new Uri("https://api.invalid/mcp"), ["read"]);
if (resource.MetadataUri.AbsolutePath != "/.well-known/oauth-protected-resource/mcp") throw new InvalidOperationException("Invalid packaged resource metadata.");
foreach (var assembly in new[]
{
    typeof(System.Security.Cryptography.Xml.SignedXml).Assembly,
    typeof(System.Security.Cryptography.Pkcs.SignedCms).Assembly,
    typeof(System.Security.Cryptography.Cose.CoseMessage).Assembly,
    typeof(System.Formats.Cbor.CborReader).Assembly,
    Assembly.Load("Microsoft.Bcl.Cryptography")
})
{
    string version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
    if (!Version.TryParse(version, out var actual) || actual < new Version(10, 0, 16))
        throw new InvalidOperationException($"Package consumer loaded an unpatched cryptography dependency: {assembly.GetName().Name} {version}.");
}
_ = typeof(ITfoxtec.Identity.Saml2.Saml2AuthnResponse).Assembly;
foreach (string name in new[] { "Microsoft.IdentityModel.Abstractions", "Microsoft.IdentityModel.JsonWebTokens", "Microsoft.IdentityModel.Logging",
    "Microsoft.IdentityModel.Tokens", "Microsoft.IdentityModel.Protocols", "Microsoft.IdentityModel.Protocols.OpenIdConnect",
    "Microsoft.IdentityModel.Tokens.Saml", "Microsoft.IdentityModel.Xml", "System.IdentityModel.Tokens.Jwt" })
{
    var assembly = Assembly.Load(name);
    string version = assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
    if (!Version.TryParse(version, out var actual) || actual.Major != 8 || actual.Minor != 25 || actual.Build != 0)
        throw new InvalidOperationException($"Package consumer loaded a mismatched IdentityModel component: {name} {version}.");
}
var services = new ServiceCollection();
services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
services.AddFeatureManagement().AddKeycloakApplicationInsightsTelemetry();
using var provider = services.BuildServiceProvider();
_ = provider.GetRequiredService<IVariantFeatureManager>();
Console.WriteLine("PASS Managed Hosting/Platform package consumer, optional telemetry disabled, and XML/PKCS/COSE/CBOR/Bcl cryptography >= 10.0.16.");
Console.WriteLine("PASS all nine IdentityModel runtime components aligned at 8.25.0.");
