using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UIAndAPI_Automation.UI.Pages
{
    public class AmazonProductPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public AmazonProductPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        
        // ============================================================

        private static By ProductTitle =>
            By.Id("productTitle");

        private static By AddToCartButton =>
            By.Id("add-to-cart-button");

        private static By QuantityDropdown =>
            By.Id("quantity");

        // ============================================================
        // VERIFY PRODUCT PAGE
        // ============================================================

        public bool IsProductPageDisplayed()
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var elements = driver.FindElements(ProductTitle);
                    return elements.Count > 0 && elements[0].Displayed;
                });
            }
            catch
            {
                return false;
            }
        }

        // ============================================================
        // GET PRODUCT TITLE
        // ============================================================

        public string GetProductTitle()
        {
            return _wait
                .Until(d => d.FindElement(ProductTitle))
                .Text
                .Trim();
        }

        // ============================================================
        // GET PRODUCT PRICE
        // ============================================================

        public string GetProductPrice()
        {
            string[] selectors =
            {
                "span.a-price span.a-offscreen",
                "span.priceToPay span.a-offscreen",
                "span.apexPriceToPay span.a-offscreen",
                "#corePrice_feature_div span.a-offscreen",
                "#corePriceDisplay_desktop_feature_div span.a-offscreen",
                "#corePrice_desktop span.a-offscreen",
                ".a-price.aok-align-center span.a-offscreen"
            };

            foreach (string selector in selectors)
            {
                try
                {
                    var elements =
                        _driver.FindElements(
                            By.CssSelector(selector));

                    foreach (var element in elements)
                    {
                        string price = element.Text.Trim();

                        if (!string.IsNullOrWhiteSpace(price))
                        {
                            TestContext.Progress.WriteLine(
                                $"Product Page Price: {price}");

                            return price;
                        }
                    }
                }
                catch
                {
                    // Try next selector
                }
            }

            TestContext.Progress.WriteLine(
                "No price element found on product page.");

            return string.Empty;
        }

        // ============================================================
        // VERIFY QUANTITY DROPDOWN
        // ============================================================

        public bool IsQuantityDropdownDisplayed()
        {
            try
            {
                return _driver.FindElement(QuantityDropdown).Displayed;
            }
            catch
            {
                return false;
            }
        }

        // ============================================================
        // RANDOM QUANTITY
        // ============================================================

        public int SelectRandomQuantity()
        {
            var dropdown =
                new SelectElement(
                    _driver.FindElement(QuantityDropdown));

            int max =
                Math.Min(dropdown.Options.Count - 1, 5);

            Random random = new Random();

            int selectedIndex =
                random.Next(1, max + 1);

            dropdown.SelectByIndex(selectedIndex);

            int quantity =
                int.Parse(dropdown.SelectedOption.Text);

            TestContext.Progress.WriteLine(
                $"Selected Quantity : {quantity}");

            return quantity;
        }

        // ============================================================
        // CLICK ADD TO CART
        // ============================================================

        public void ClickAddToCart()
        {
            IWebElement button =
                _wait.Until(driver =>
                {
                    try
                    {
                        IWebElement element =
                            driver.FindElement(AddToCartButton);

                        return element.Displayed &&
                               element.Enabled
                            ? element
                            : null;
                    }
                    catch
                    {
                        return null;
                    }
                });

            ((IJavaScriptExecutor)_driver)
                .ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});",
                    button);

            Thread.Sleep(500);

            try
            {
                button.Click();
            }
            catch
            {
                ((IJavaScriptExecutor)_driver)
                    .ExecuteScript(
                        "arguments[0].click();",
                        button);
            }
        }

        

        public void WaitForAddToCartCompletion()
        {
            _wait.Until(driver =>
            {
                try
                {
                    return
                        driver.Url.Contains("cart") ||
                        driver.PageSource.Contains("Added to Cart") ||
                        driver.PageSource.Contains("added to cart");
                }
                catch
                {
                    return false;
                }
            });

            TestContext.Progress.WriteLine(
                "Product successfully added to cart.");
        }
    }
}