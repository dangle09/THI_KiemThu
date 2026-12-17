using Microsoft.Extensions.Configuration;
using NUnit.Framework;

namespace SauceDemo.Exam.De07.Config;

public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";
    public string FirstName { get; set; } = "Test";
    public string LastName { get; set; } = "User";
    public string PostalCode { get; set; } = "10000";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = false;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";
    public string FirstName { get; set; } = "Test";
    public string LastName { get; set; } = "User";
    public string PostalCode { get; set; } = "10000";

    public static TestSettings Load()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(TestContext.CurrentContext.TestDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = new TestSettings();
        config.Bind(settings);

        var envHeadless = Environment.GetEnvironmentVariable("HEADLESS");
        if (bool.TryParse(envHeadless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        return settings;
    }
}