using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UIAndAPI_Automation.UI.Pages
{
    public class AmazonCartPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;


        public AmazonCartPage(IWebDriver driver)
        {
            _driver = driver;

            _wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(20)
            );
        }


        // ============================================================
        // LOCATORS
        // ============================================================

        private static By CartCount =>
            By.Id("nav-cart-count");


        private static By CartLink =>
            By.Id("nav-cart");


        // ============================================================
        // GET CART COUNT
        // ============================================================

        public int GetCartCount()
        {
            return _wait.Until(driver =>
            {
                try
                {
                    IWebElement countElement =
                        driver.FindElement(
                            CartCount
                        );


                    string countText =
                        countElement.Text.Trim();


                    if (
                        int.TryParse(
                            countText,
                            out int count
                        )
                    )
                    {
                        return count;
                    }


                    return -1;
                }
                catch (
                    StaleElementReferenceException
                )
                {
                    return -1;
                }
                catch (NoSuchElementException)
                {
                    return -1;
                }
            });
        }


        
        // OPEN CART
        
        public void OpenCart()
        {
            IWebElement cartLink =
                _wait.Until(driver =>
                {
                    try
                    {
                        IWebElement element =
                            driver.FindElement(
                                CartLink
                            );

                        return element.Displayed &&
                               element.Enabled
                            ? element
                            : null;
                    }
                    catch (NoSuchElementException)
                    {
                        return null;
                    }
                    catch (
                        StaleElementReferenceException
                    )
                    {
                        return null;
                    }
                });


            cartLink.Click();


            TestContext.Progress.WriteLine(
                "Cart opened successfully."
            );
        }


        
        // GET QUANTITY OF PRODUCT IN CART
       

        public int GetProductQuantityInCart()
        {
            string[] quantitySelectors =
            {
                "select[name='quantity']",
                "select.sc-update-quantity-select",
                "span[data-a-selector='value']"
            };


            foreach (string selector in quantitySelectors)
            {
                var elements =
                    _driver.FindElements(
                        By.CssSelector(selector)
                    );


                foreach (IWebElement element in elements)
                {
                    try
                    {
                        if (!element.Displayed)
                        {
                            continue;
                        }


                        if (
                            element.TagName.Equals(
                                "select",
                                StringComparison.OrdinalIgnoreCase
                            )
                        )
                        {
                            SelectElement select =
                                new SelectElement(element);


                            string selectedValue =
                                select
                                    .SelectedOption
                                    .GetAttribute("value");


                            if (
                                int.TryParse(
                                    selectedValue,
                                    out int quantity
                                )
                            )
                            {
                                return quantity;
                            }
                        }


                        string text =
                            element.Text.Trim();


                        if (
                            int.TryParse(
                                text,
                                out int textQuantity
                            )
                        )
                        {
                            return textQuantity;
                        }
                    }
                    catch (
                        StaleElementReferenceException
                    )
                    {
                        // Try next element.
                    }
                }
            }


            return -1;
        }
    }
}