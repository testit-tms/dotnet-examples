using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using Tms.Adapter.Appium;

namespace AppiumXUnitTests;

public static class DriverFactory
{
    public static (IWebDriver Driver, IAppiumSession Session) Create()
    {
        var appiumUrl = Environment.GetEnvironmentVariable("APPIUM_URL") ?? "http://127.0.0.1:4723";
        var options = new AppiumOptions();
        options.PlatformName = DetectPlatformName();
        options.BrowserName = "chrome";
        options.AutomationName = "Chromium";
        options.AddAdditionalAppiumOption("goog:chromeOptions", ChromeOptions());
        var chromedriver = Environment.GetEnvironmentVariable("APPIUM_CHROMEDRIVER");
        if (!string.IsNullOrWhiteSpace(chromedriver))
        {
            options.AddAdditionalAppiumOption("appium:chromedriverExecutable", chromedriver.Trim());
        }

        // AppiumDriver is abstract in Appium.WebDriver 5.x; Chromium browser sessions need a thin concrete type.
        var driver = new ChromiumDriver(new Uri(appiumUrl), options);
        IAppiumSession session = new SeleniumAppiumSession(driver);
        return (driver, session);
    }

    private sealed class ChromiumDriver : AppiumDriver
    {
        public ChromiumDriver(Uri remoteAddress, AppiumOptions driverOptions)
            : base(remoteAddress, driverOptions.ToCapabilities())
        {
        }
    }

    private static Dictionary<string, object> ChromeOptions()
    {
        var args = new List<string> { "--proxy-auto-detect" };
        var proxy = FirstNonBlank(
            Environment.GetEnvironmentVariable("HTTPS_PROXY"),
            Environment.GetEnvironmentVariable("HTTP_PROXY"));
        if (proxy != null)
        {
            args.Add($"--proxy-server={proxy}");
        }

        var extra = Environment.GetEnvironmentVariable("APPIUM_CHROME_ARGS");
        if (!string.IsNullOrWhiteSpace(extra))
        {
            args.AddRange(extra.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }

        var options = new Dictionary<string, object> { ["args"] = args };
        var binary = Environment.GetEnvironmentVariable("APPIUM_CHROME_BINARY");
        if (!string.IsNullOrWhiteSpace(binary))
        {
            options["binary"] = binary.Trim();
        }

        return options;
    }

    private static string? FirstNonBlank(string? first, string? second)
    {
        if (!string.IsNullOrWhiteSpace(first))
        {
            return first.Trim();
        }

        if (!string.IsNullOrWhiteSpace(second))
        {
            return second.Trim();
        }

        return null;
    }

    private static string DetectPlatformName()
    {
        var overridePlatform = Environment.GetEnvironmentVariable("APPIUM_PLATFORM");
        if (!string.IsNullOrWhiteSpace(overridePlatform))
        {
            return overridePlatform;
        }

        if (OperatingSystem.IsWindows())
        {
            return "windows";
        }

        if (OperatingSystem.IsMacOS())
        {
            return "mac";
        }

        return "linux";
    }
}

public sealed class SeleniumAppiumSession : IAppiumSession
{
    private readonly IWebDriver _driver;

    public SeleniumAppiumSession(IWebDriver driver) => _driver = driver;

    public byte[]? GetScreenshotPng()
    {
        if (_driver is not ITakesScreenshot takesScreenshot)
        {
            return null;
        }

        return takesScreenshot.GetScreenshot().AsByteArray;
    }

    public string? GetPageSource() => _driver.PageSource;

    public string? GetLogs(string logType)
    {
        try
        {
            var entries = _driver.Manage().Logs.GetLog(logType);
            return string.Join(Environment.NewLine, entries.Select(e => e.ToString()));
        }
        catch
        {
            return null;
        }
    }
}
