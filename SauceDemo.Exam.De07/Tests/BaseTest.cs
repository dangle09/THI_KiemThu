using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De07.Config;

namespace SauceDemo.Exam.De07.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Y5 & Y6).
/// Nhiệm vụ nhóm:
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Headless, WindowSize).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        Driver = CreateWebDriver(Settings);
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(Settings.TimeoutSeconds);

        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        TestContext.Progress.WriteLine($"[END]   {TestContext.CurrentContext.Test.Name} | Status={outcome}");

        try
        {
            if (outcome == TestStatus.Failed && Driver is ITakesScreenshot screenshotDriver)
            {
                CaptureFailureScreenshot(screenshotDriver, TestContext.CurrentContext.Test.Name);
            }
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[WARN]  Không thể chụp ảnh màn hình khi test FAIL: {ex.Message}");
        }
        finally
        {
            Driver?.Quit();
            Driver?.Dispose();
        }
    }

    protected void LogStep(string message)
    {
        TestContext.Progress.WriteLine($"[STEP]  {TestContext.CurrentContext.Test.Name} | {message}");
    }

    private static IWebDriver CreateWebDriver(TestSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Browser))
        {
            throw new ArgumentException("Cấu hình Browser trong appsettings.json không được để trống.");
        }

        return settings.Browser.Trim().ToLowerInvariant() switch
        {
            "chrome" => CreateChromeDriver(settings),
            _ => throw new NotSupportedException(
                $"Browser '{settings.Browser}' chưa được hỗ trợ. Hiện tại chỉ hỗ trợ: Chrome.")
        };
    }

    private static ChromeDriver CreateChromeDriver(TestSettings settings)
    {
        var options = new ChromeOptions();

        if (settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={settings.WindowSize}");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        return new ChromeDriver(options);
    }

    private static void CaptureFailureScreenshot(ITakesScreenshot screenshotDriver, string testName)
    {
        var screenshotsDir = ResolveScreenshotsDirectory();
        Directory.CreateDirectory(screenshotsDir);

        var invalidChars = Path.GetInvalidFileNameChars();
        var safeTestName = new string(testName.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filePath = Path.Combine(screenshotsDir, $"{safeTestName}_{timestamp}.png");

        screenshotDriver.GetScreenshot().SaveAsFile(filePath);
        TestContext.AddTestAttachment(filePath, $"Failure screenshot for {testName}");
        TestContext.Progress.WriteLine($"[SCREENSHOT] {filePath}");
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null)
        {
            var hasProjectFile = File.Exists(Path.Combine(dir.FullName, "SauceDemo.Exam.De07.csproj"));
            var hasGitDir = Directory.Exists(Path.Combine(dir.FullName, ".git"));
            if (hasProjectFile || hasGitDir)
            {
                return Path.Combine(dir.FullName, "screenshots");
            }

            dir = dir.Parent;
        }

        return Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
    }
}
