using OpenQA.Selenium;
using Tms.Adapter.Appium;
using Tms.Adapter.Core.Attributes;
using Tms.Adapter.XUnit.Attributes;

namespace AppiumXUnitTests.Tests;

public class AppiumSiteTests : IDisposable
{
    private static readonly TimeSpan WaitTimeout = TimeSpan.FromSeconds(20);

    private readonly IWebDriver _driver;
    private readonly AppiumListener _listener;

    public AppiumSiteTests()
    {
        var (driver, session) = DriverFactory.Create();
        _driver = driver;
        _listener = new AppiumListener()
            .SaveScreenshots(true)
            .SavePageSource(true)
            .IncludeAppiumSteps(true)
            .SetDriver(session);
    }

    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }

    [TmsFact]
    public void Appium_Site_Failed()
    {
        try
        {
            OpenPage();
            var title = GetElementByXpath("//h1");
            Assert.Contains("INTENTIONAL_FAIL", title.Text);
        }
        catch
        {
            _listener.OnFail();
            throw;
        }
    }

    [TmsFact]
    public void Appium_Site_Success()
    {
        try
        {
            OpenPage();
            var title = GetElementByXpath("//h1");
            Assert.Contains("платформа управления тестированием", title.Text, StringComparison.Ordinal);
        }
        catch
        {
            _listener.OnFail();
            throw;
        }
    }

    [Step]
    [Title("openPage")]
    private void OpenPage()
    {
        _listener.BeforeCommand("openPage");
        try
        {
            _driver.Navigate().GoToUrl("https://testit.software/");
            AssertPageLoaded();
            _listener.AfterCommand(true);
        }
        catch
        {
            _listener.AfterCommand(false);
            throw;
        }
    }

    [Step]
    [Title("Search element by xpath")]
    private IWebElement GetElementByXpath(string xpath)
    {
        _listener.BeforeCommand("Search element by xpath");
        try
        {
            var element = WaitForXpath(xpath);
            _listener.AfterCommand(true);
            return element;
        }
        catch
        {
            _listener.AfterCommand(false);
            throw;
        }
    }

    private IWebElement AssertPageLoaded()
    {
        var title = WaitForXpath("//h1");
        var url = _driver.Url ?? string.Empty;
        var text = title.Text ?? string.Empty;
        if (url.StartsWith("chrome-error://", StringComparison.Ordinal)
            || text.Contains("Не удается получить доступ", StringComparison.Ordinal))
        {
            throw new InvalidOperationException(
                "Appium Chrome could not open https://testit.software/ (chrome error page). "
                + "Appium uses a clean Chromium profile (unlike local ChromeDriver). "
                + "Set HTTPS_PROXY/HTTP_PROXY or APPIUM_CHROME_ARGS, then retry. "
                + $"url={url}, h1={text}");
        }

        return title;
    }

    private IWebElement WaitForXpath(string xpath)
    {
        var deadline = DateTime.UtcNow + WaitTimeout;
        Exception? last = null;
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                var element = _driver.FindElement(By.XPath(xpath));
                if (element.Displayed)
                {
                    return element;
                }
            }
            catch (Exception ex) when (ex is NoSuchElementException or StaleElementReferenceException)
            {
                last = ex;
            }

            Thread.Sleep(200);
        }

        throw new WebDriverTimeoutException($"Timed out after {WaitTimeout.TotalSeconds}s waiting for {xpath}", last);
    }
}
