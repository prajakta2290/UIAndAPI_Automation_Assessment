using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace UIAndAPI_Automation.Utilities
{
    public static class WebDriverFactory
    {
        // ============================================================
        // CREATE CHROME DRIVER
        // ============================================================

        public static IWebDriver CreateChromeDriver()
        {
            var options = new ChromeOptions();


            // Open browser maximized
            options.AddArgument(
                "--start-maximized"
            );


            // Disable browser notifications
            options.AddArgument(
                "--disable-notifications"
            );


            // Disable popup blocking
            options.AddArgument(
                "--disable-popup-blocking"
            );


            // Create Chrome browser
            IWebDriver driver =
                new ChromeDriver(options);


            // Implicit wait
            driver.Manage()
                .Timeouts()
                .ImplicitWait =
                TimeSpan.FromSeconds(5);


            // Page load timeout
            driver.Manage()
                .Timeouts()
                .PageLoad =
                TimeSpan.FromSeconds(60);


            return driver;
        }
    }
}