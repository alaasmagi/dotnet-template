using Web.Configuration;

namespace Tests;

public class RequiredConfigurationTests
{
    private string? _originalAppPort;

    [SetUp]
    public void SetUp()
    {
        _originalAppPort = Environment.GetEnvironmentVariable("APP_PORT");
    }

    [TearDown]
    public void TearDown()
    {
        Environment.SetEnvironmentVariable("APP_PORT", _originalAppPort);
    }

    [Test]
    public void AppPort_Set_ReturnsPort()
    {
        Environment.SetEnvironmentVariable("APP_PORT", "8080");

        Assert.That(RequiredConfiguration.AppPort(), Is.EqualTo(8080));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("abc")]
    [TestCase("0")]
    public void AppPort_MissingOrInvalid_Throws(string? value)
    {
        Environment.SetEnvironmentVariable("APP_PORT", value);

        Assert.That(() => RequiredConfiguration.AppPort(), Throws.InvalidOperationException);
    }
}
