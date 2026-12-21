using Soenneker.Tests.Unit;

namespace Soenneker.Dtos.LaunchSettings.Tests;

public sealed class LaunchSettingsTests : UnitTest
{
    [Test]
    public void DefaultsAreMutableAndIsolated()
    {
        var settings = new LaunchSettings();
        settings.Profiles["local"] = new LaunchProfile();
        settings.Profiles["local"].EnvironmentVariables["key"] = "value";
        if (new LaunchSettings().Profiles.Count != 0 || new LaunchProfile().EnvironmentVariables.Count != 0 ||
            settings.Profiles["local"].EnvironmentVariables["key"] != "value")
            throw new System.InvalidOperationException("Unexpected shared or discarded settings.");
    }

    [Test]
    public void DeserializationPreservesExplicitNullsAndAssignedValues()
    {
        const string json = """{"profiles":{"local":{"environmentVariables":null},"other":{"environmentVariables":{"key":"value"}}}}""";
        var settings = System.Text.Json.JsonSerializer.Deserialize<LaunchSettings>(json)!;
        if (settings.Profiles["local"].EnvironmentVariables != null || settings.Profiles["other"].EnvironmentVariables["key"] != "value")
            throw new System.InvalidOperationException("Unexpected environment variables.");

        if (System.Text.Json.JsonSerializer.Deserialize<LaunchSettings>("""{"profiles":null}""")!.Profiles != null)
            throw new System.InvalidOperationException("Unexpected profiles.");
    }
}
