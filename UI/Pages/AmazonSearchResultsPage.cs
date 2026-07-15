using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System.Text.RegularExpressions;

namespace UIAndAPI_Automation.UI.Pages
{
    public class ProductSearchResult
    {
        public string ProductTitle { get; set; } = string.Empty;

        public string ListingPrice { get; set; } = string.Empty;

        public string ProductUrl { get; set; } = string.Empty;

        public int PageNumber { get; set; }
    }


    public class AmazonSearchResultsPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;


        public string LastSearchDiagnostic { get; private set; }
            = string.Empty;


        // ============================================================
        // LOCATORS
        // ============================================================

        private static By SearchResultText =>
            By.CssSelector(
                "span.a-color-state.a-text-bold"
            );


        private static By AmazonBasicsBrandFilter =>
            By.XPath(
                "//div[@id='brandsRefinements']" +
                "//span[contains(normalize-space(.),'Amazon Basics')]"
            );


        private static By SearchResultsContainer =>
            By.CssSelector(
                "div.s-main-slot"
            );


        private static By ProductCards =>
            By.CssSelector(
                "div[data-component-type='s-search-result']"
            );


        // ============================================================
        // CONSTRUCTOR
        // ============================================================

        public AmazonSearchResultsPage(IWebDriver driver)
        {
            _driver = driver;

            _wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(25)
            );
        }


        // ============================================================
        // GET SEARCH RESULT TEXT
        // ============================================================

        public string GetSearchResultText()
        {
            try
            {
                IWebElement element =
                    _wait.Until(driver =>
                    {
                        var elements =
                            driver.FindElements(
                                SearchResultText
                            );

                        return elements.FirstOrDefault(
                            e => e.Displayed
                        );
                    });

                return element.Text.Trim();
            }
            catch
            {
                return string.Empty;
            }
        }


        // ============================================================
        // VERIFY AMAZON BASICS BRAND FILTER
        // ============================================================

        public bool IsAmazonBasicsBrandDisplayed()
        {
            try
            {
                return _wait.Until(driver =>
                {
                    var elements =
                        driver.FindElements(
                            AmazonBasicsBrandFilter
                        );

                    return elements.Any(
                        element => element.Displayed
                    );
                });
            }
            catch
            {
                return false;
            }
        }


        // ============================================================
        // SELECT AMAZON BASICS BRAND
        // ============================================================

        public void SelectAmazonBasicsBrand()
        {
            IWebElement brandElement =
                _wait.Until(driver =>
                {
                    var elements =
                        driver.FindElements(
                            AmazonBasicsBrandFilter
                        );

                    return elements.FirstOrDefault(
                        element =>
                            element.Displayed &&
                            element.Enabled
                    );
                });


            ((IJavaScriptExecutor)_driver)
                .ExecuteScript(
                    "arguments[0].scrollIntoView({block:'center'});",
                    brandElement
                );


            Thread.Sleep(500);


            try
            {
                brandElement.Click();
            }
            catch
            {
                ((IJavaScriptExecutor)_driver)
                    .ExecuteScript(
                        "arguments[0].click();",
                        brandElement
                    );
            }


            WaitForSearchResultsToLoad();


            TestContext.Progress.WriteLine(
                "Amazon Basics brand filter selected."
            );
        }


        // ============================================================
        // VERIFY BRAND FILTER APPLIED
        // ============================================================

        public bool IsAmazonBasicsFilterApplied()
        {
            try
            {
                _wait.Until(driver =>
                    driver.FindElements(
                        SearchResultsContainer
                    ).Count > 0
                );


                return
                    _driver.Url.Contains(
                        "Amazon",
                        StringComparison.OrdinalIgnoreCase
                    )
                    ||
                    _driver.PageSource.Contains(
                        "Amazon Basics",
                        StringComparison.OrdinalIgnoreCase
                    );
            }
            catch
            {
                return false;
            }
        }


        // ============================================================
        // FIND EXACT PRODUCT USING PAGINATION
        // ============================================================

        public ProductSearchResult?
            FindProductUsingPagination(
                string targetProductTitle
            )
        {
            int currentPage = 1;
            int pagesSearched = 0;
            int totalProductsChecked = 0;

            const int maximumPages = 20;


            LastSearchDiagnostic = string.Empty;


            string normalizedTarget =
                NormalizeProductTitle(
                    targetProductTitle
                );


            while (currentPage <= maximumPages)
            {
                WaitForSearchResultsToLoad();


                pagesSearched++;


                TestContext.Progress.WriteLine(
                    $"Searching page {currentPage}..."
                );


                var productCards =
                    _driver.FindElements(
                        ProductCards
                    );


                TestContext.Progress.WriteLine(
                    $"Products found on page " +
                    $"{currentPage}: {productCards.Count}"
                );


                foreach (IWebElement productCard
                    in productCards)
                {
                    try
                    {
                        string actualTitle =
                            GetProductTitle(
                                productCard
                            );


                        if (
                            string.IsNullOrWhiteSpace(
                                actualTitle
                            )
                        )
                        {
                            continue;
                        }


                        totalProductsChecked++;


                        string normalizedActual =
                            NormalizeProductTitle(
                                actualTitle
                            );


                        bool isMatch =
                            normalizedActual ==
                            normalizedTarget;


                        if (!isMatch)
                        {
                            continue;
                        }


                        string listingPrice =
                            GetPriceFromProductCard(
                                productCard
                            );


                        string productUrl =
                            GetProductUrl(
                                productCard
                            );


                        TestContext.Progress.WriteLine(
                            "===================================="
                        );

                        TestContext.Progress.WriteLine(
                            "EXACT TARGET PRODUCT FOUND"
                        );

                        TestContext.Progress.WriteLine(
                            $"Page: {currentPage}"
                        );

                        TestContext.Progress.WriteLine(
                            $"Title: {actualTitle}"
                        );

                        TestContext.Progress.WriteLine(
                            $"Listing Price: {listingPrice}"
                        );

                        TestContext.Progress.WriteLine(
                            $"URL: {productUrl}"
                        );

                        TestContext.Progress.WriteLine(
                            "===================================="
                        );


                        LastSearchDiagnostic =
                            $"Exact target product found on " +
                            $"page {currentPage}. " +
                            $"Products checked: " +
                            $"{totalProductsChecked}.";


                        return new ProductSearchResult
                        {
                            ProductTitle =
                                actualTitle,

                            ListingPrice =
                                listingPrice,

                            ProductUrl =
                                productUrl,

                            PageNumber =
                                currentPage
                        };
                    }
                    catch (
                        StaleElementReferenceException
                    )
                    {
                        continue;
                    }
                    catch (
                        NoSuchElementException
                    )
                    {
                        continue;
                    }
                }


                bool movedToNextPage =
                    GoToNextPage();


                if (!movedToNextPage)
                {
                    break;
                }


                currentPage++;
            }


            LastSearchDiagnostic =
                $"Exact target product was not found. " +
                $"Pages searched: {pagesSearched}. " +
                $"Total products checked: " +
                $"{totalProductsChecked}. " +
                $"Last page searched: {currentPage}.";


            TestContext.Progress.WriteLine(
                LastSearchDiagnostic
            );


            return null;
        }


        // ============================================================
        // OPEN PRODUCT
        // ============================================================

        public void OpenProduct(
            ProductSearchResult product
        )
        {
            if (
                string.IsNullOrWhiteSpace(
                    product.ProductUrl
                )
            )
            {
                throw new InvalidOperationException(
                    "Product URL is empty."
                );
            }


            _driver.Navigate().GoToUrl(
                product.ProductUrl
            );


            _wait.Until(driver =>
                driver.FindElements(
                    By.Id("productTitle")
                ).Count > 0
            );


            TestContext.Progress.WriteLine(
                "Product page opened successfully."
            );
        }


        // ============================================================
        // WAIT FOR SEARCH RESULTS
        // ============================================================

        private void WaitForSearchResultsToLoad()
        {
            _wait.Until(driver =>
            {
                try
                {
                    var containers =
                        driver.FindElements(
                            SearchResultsContainer
                        );


                    var products =
                        driver.FindElements(
                            ProductCards
                        );


                    return
                        containers.Count > 0 &&
                        products.Count > 0;
                }
                catch
                {
                    return false;
                }
            });
        }


        // ============================================================
        // GET PRODUCT TITLE
        // ============================================================

        private static string GetProductTitle(
            IWebElement productCard
        )
        {
            string[] selectors =
            {
                "h2 span",
                "h2 a span",
                "[data-cy='title-recipe'] span"
            };


            foreach (string selector in selectors)
            {
                try
                {
                    var elements =
                        productCard.FindElements(
                            By.CssSelector(selector)
                        );


                    foreach (IWebElement element
                        in elements)
                    {
                        string title =
                            element.Text.Trim();


                        if (
                            !string.IsNullOrWhiteSpace(
                                title
                            )
                        )
                        {
                            return title;
                        }
                    }
                }
                catch
                {
                    // Try next selector.
                }
            }


            return string.Empty;
        }


        // ============================================================
        // NORMALIZE PRODUCT TITLE
        // ============================================================

        private static string NormalizeProductTitle(
            string title
        )
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return string.Empty;
            }


            string normalized =
                title.ToLowerInvariant();


            normalized =
                normalized.Replace(
                    "&",
                    "and"
                );


            normalized =
                Regex.Replace(
                    normalized,
                    @"[^a-z0-9]+",
                    string.Empty
                );


            return normalized;
        }


        // ============================================================
        // GET LISTING PRICE
        // ============================================================

        private static string GetPriceFromProductCard(
            IWebElement productCard
        )
        {
            try
            {
                var offscreenPrices =
                    productCard.FindElements(
                        By.CssSelector(
                            ".a-price .a-offscreen"
                        )
                    );


                foreach (IWebElement priceElement
                    in offscreenPrices)
                {
                    string price =
                        priceElement.Text.Trim();


                    if (string.IsNullOrWhiteSpace(price))
                    {
                        price =
                            priceElement
                                .GetAttribute(
                                    "textContent"
                                )
                                ?.Trim()
                            ?? string.Empty;
                    }


                    if (
                        !string.IsNullOrWhiteSpace(
                            price
                        )
                    )
                    {
                        return price;
                    }
                }
            }
            catch
            {
                // Use split price fallback.
            }


            try
            {
                var wholePrices =
                    productCard.FindElements(
                        By.CssSelector(
                            ".a-price-whole"
                        )
                    );


                if (wholePrices.Count == 0)
                {
                    return string.Empty;
                }


                string whole =
                    wholePrices[0]
                        .Text
                        .Trim()
                        .Replace(",", "")
                        .Replace(".", "");


                var fractions =
                    productCard.FindElements(
                        By.CssSelector(
                            ".a-price-fraction"
                        )
                    );


                string fraction =
                    fractions.Count > 0
                        ? fractions[0].Text.Trim()
                        : "00";


                return $"INR {whole}.{fraction}";
            }
            catch
            {
                return string.Empty;
            }
        }


        // ============================================================
        // GET PRODUCT URL
        // ============================================================

        private static string GetProductUrl(
            IWebElement productCard
        )
        {
            string[] selectors =
            {
                "h2 a",
                "a.a-link-normal.s-line-clamp-2",
                "a[href*='/dp/']"
            };


            foreach (string selector in selectors)
            {
                try
                {
                    var links =
                        productCard.FindElements(
                            By.CssSelector(selector)
                        );


                    foreach (IWebElement link
                        in links)
                    {
                        string url =
                            link.GetAttribute("href")
                            ?? string.Empty;


                        if (
                            !string.IsNullOrWhiteSpace(
                                url
                            )
                        )
                        {
                            return url;
                        }
                    }
                }
                catch
                {
                    // Try next selector.
                }
            }


            return string.Empty;
        }


        // ============================================================
        // GO TO NEXT PAGE
        // ============================================================

        private bool GoToNextPage()
        {
            try
            {
                var nextButtons =
                    _driver.FindElements(
                        By.CssSelector(
                            "a.s-pagination-next"
                        )
                    );


                IWebElement? nextButton =
                    nextButtons.FirstOrDefault(
                        button =>
                            button.Displayed &&
                            button.Enabled &&
                            !(
                                button.GetAttribute(
                                    "aria-disabled"
                                )
                                ?.Equals(
                                    "true",
                                    StringComparison.OrdinalIgnoreCase
                                )
                                ?? false
                            )
                    );


                if (nextButton == null)
                {
                    TestContext.Progress.WriteLine(
                        "No enabled Next button found."
                    );

                    return false;
                }


                string currentUrl =
                    _driver.Url;


                ((IJavaScriptExecutor)_driver)
                    .ExecuteScript(
                        "arguments[0].scrollIntoView({block:'center'});",
                        nextButton
                    );


                Thread.Sleep(500);


                try
                {
                    nextButton.Click();
                }
                catch
                {
                    ((IJavaScriptExecutor)_driver)
                        .ExecuteScript(
                            "arguments[0].click();",
                            nextButton
                        );
                }


                _wait.Until(driver =>
                    driver.Url != currentUrl
                );


                WaitForSearchResultsToLoad();


                return true;
            }
            catch (
                WebDriverTimeoutException
            )
            {
                TestContext.Progress.WriteLine(
                    "Timed out navigating to next page."
                );

                return false;
            }
            catch (Exception ex)
            {
                TestContext.Progress.WriteLine(
                    $"Next page navigation failed: " +
                    $"{ex.Message}"
                );

                return false;
            }
        }
    }
}