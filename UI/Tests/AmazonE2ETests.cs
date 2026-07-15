using NUnit.Framework;
using OpenQA.Selenium;
using UIAndAPI_Automation.UI.Pages;
using UIAndAPI_Automation.Utilities;
using System.Text.RegularExpressions;

namespace UIAndAPI_Automation.UI.Tests
{
    [TestFixture]
    public class AmazonE2ETests
    {
        private IWebDriver _driver = null!;

        private AmazonHomePage _homePage = null!;

        private AmazonSearchResultsPage
            _searchResultsPage = null!;

        private AmazonProductPage
            _productPage = null!;

        private AmazonCartPage
            _cartPage = null!;


        // ============================================================
        // EXACT ASSESSMENT PRODUCT - DO NOT CHANGE
        // ============================================================

        private const string TargetProductTitle =
            "Amazon Basics Laptop Bag Sleeve Case Cover Pouch " +
            "with Handle for Men & Women | 15.6 Inch Laptop " +
            "with Padded Laptop Compartment | Zipper Closure | " +
            "Water Repellent Nylon Fabric (Grey)";


        // ============================================================
        // SETUP
        // ============================================================

        [SetUp]
        public void Setup()
        {
            _driver =
                WebDriverFactory.CreateChromeDriver();


            _homePage =
                new AmazonHomePage(_driver);


            _searchResultsPage =
                new AmazonSearchResultsPage(_driver);


            _productPage =
                new AmazonProductPage(_driver);


            _cartPage =
                new AmazonCartPage(_driver);
        }


        // ============================================================
        // COMPLETE UI END-TO-END TEST
        // ============================================================

        [Test]
        public void AmazonBasics_CompleteEndToEndScenario()
        {
            // ========================================================
            // STEP 1: OPEN AMAZON
            // ========================================================

            _homePage.NavigateToAmazon();


            TestContext.Progress.WriteLine(
                "STEP 1 PASSED - Amazon opened."
            );


            // ========================================================
            // STEP 2: SEARCH AMAZONBASICS
            // ========================================================

            _homePage.SearchForProduct(
                "Amazonbasics"
            );


            TestContext.Progress.WriteLine(
                "STEP 2 PASSED - Search completed."
            );


            // ========================================================
            // STEP 3: VERIFY SEARCH RESULT TEXT
            // ========================================================

            string actualSearchText =
                _searchResultsPage
                    .GetSearchResultText();


            Assert.That(
                actualSearchText,
                Does.Contain(
                    "Amazonbasics"
                ).IgnoreCase,
                $"Expected search result text to " +
                $"contain 'Amazonbasics', but actual " +
                $"text was '{actualSearchText}'."
            );


            TestContext.Progress.WriteLine(
                "STEP 3 PASSED - Search text verified."
            );


            // ========================================================
            // STEP 4: VERIFY AMAZON BASICS BRAND FILTER
            // ========================================================

            bool isBrandDisplayed =
                _searchResultsPage
                    .IsAmazonBasicsBrandDisplayed();


            Assert.That(
                isBrandDisplayed,
                Is.True,
                "Amazon Basics brand filter was not displayed."
            );


            TestContext.Progress.WriteLine(
                "STEP 4 PASSED - Brand filter found."
            );


            // ========================================================
            // STEP 5: SELECT AMAZON BASICS BRAND
            // ========================================================

            _searchResultsPage
                .SelectAmazonBasicsBrand();


            TestContext.Progress.WriteLine(
                "STEP 5 PASSED - Brand selected."
            );


            // ========================================================
            // STEP 6: VERIFY FILTER APPLIED
            // ========================================================

            bool isFilterApplied =
                _searchResultsPage
                    .IsAmazonBasicsFilterApplied();


            Assert.That(
                isFilterApplied,
                Is.True,
                "Amazon Basics brand filter was not applied."
            );


            TestContext.Progress.WriteLine(
                "STEP 6 PASSED - Brand filter verified."
            );


            // ========================================================
            // STEP 7: FIND EXACT TARGET USING PAGINATION
            // ========================================================

            ProductSearchResult? product =
                _searchResultsPage
                    .FindProductUsingPagination(
                        TargetProductTitle
                    );


            // ========================================================
            // LIVE SITE PRODUCT UNAVAILABLE HANDLING
            // ========================================================

            if (product == null)
            {
                string message =
                    "The exact product required " +
                    "is not available in the " +
                    "current live Amazon search results. " +
                    _searchResultsPage.LastSearchDiagnostic;


                TestContext.Progress.WriteLine(
                    "============================================"
                );


                TestContext.Progress.WriteLine(
                    "EXACT TARGET PRODUCT NOT AVAILABLE"
                );


                TestContext.Progress.WriteLine(
                    $"Required Product: {TargetProductTitle}"
                );


                TestContext.Progress.WriteLine(
                    message
                );


                TestContext.Progress.WriteLine(
                    "No fallback product was selected."
                );


                TestContext.Progress.WriteLine(
                    "============================================"
                );


                Assert.Inconclusive(message);

                return;
            }


            TestContext.Progress.WriteLine(
                "STEP 7 PASSED - Exact target product found."
            );


            // ========================================================
            // STEP 8: VERIFY LISTING INFORMATION
            // ========================================================

            Assert.Multiple(() =>
            {
                Assert.That(
                    product.ProductTitle,
                    Is.Not.Null.And.Not.Empty,
                    "Product title was empty."
                );


                Assert.That(
                    product.ListingPrice,
                    Is.Not.Null.And.Not.Empty,
                    "Listing price was not found."
                );


                Assert.That(
                    product.ProductUrl,
                    Is.Not.Null.And.Not.Empty,
                    "Product URL was not found."
                );


                Assert.That(
                    product.PageNumber,
                    Is.GreaterThan(0),
                    "Invalid product page number."
                );
            });


            TestContext.Progress.WriteLine(
                $"Listing Price: {product.ListingPrice}"
            );


            // ========================================================
            // STEP 9: OPEN PRODUCT PAGE
            // ========================================================

            _searchResultsPage.OpenProduct(
                product
            );


            bool productPageDisplayed =
                _productPage
                    .IsProductPageDisplayed();


            Assert.That(
                productPageDisplayed,
                Is.True,
                "Product page was not displayed."
            );


            TestContext.Progress.WriteLine(
                "STEP 9 PASSED - Product page displayed."
            );


            // ========================================================
            // STEP 10: GET PRODUCT PAGE PRICE
            // ========================================================

            string productPagePrice =
                _productPage
                    .GetProductPrice();


            Assert.That(
                productPagePrice,
                Is.Not.Null.And.Not.Empty,
                "Product page price was not found."
            );


            TestContext.Progress.WriteLine(
                $"Product Page Price: {productPagePrice}"
            );


            // ========================================================
            // STEP 11: COMPARE LISTING AND PRODUCT PAGE PRICE
            // ========================================================

            string normalizedListingPrice =
                NormalizePrice(
                    product.ListingPrice
                );


            string normalizedProductPagePrice =
                NormalizePrice(
                    productPagePrice
                );


            Assert.That(
                normalizedProductPagePrice,
                Is.EqualTo(
                    normalizedListingPrice
                ),
                $"Price mismatch. " +
                $"Listing price: {product.ListingPrice}. " +
                $"Product page price: {productPagePrice}."
            );


            TestContext.Progress.WriteLine(
                "STEP 11 PASSED - Prices match."
            );


            // ========================================================
            // STEP 12: VERIFY QUANTITY DROPDOWN
            // ========================================================

            bool quantityDisplayed =
                _productPage
                    .IsQuantityDropdownDisplayed();


            Assert.That(
                quantityDisplayed,
                Is.True,
                "Quantity dropdown was not displayed."
            );


            // ========================================================
            // STEP 13: SELECT RANDOM QUANTITY
            // ========================================================

            int selectedQuantity =
                _productPage
                    .SelectRandomQuantity();


            Assert.That(
                selectedQuantity,
                Is.GreaterThan(0),
                "Invalid random quantity selected."
            );


            TestContext.Progress.WriteLine(
                $"STEP 13 PASSED - Random quantity " +
                $"selected: {selectedQuantity}."
            );


            // ========================================================
            // STEP 14: ADD TO CART
            // ========================================================

            _productPage.ClickAddToCart();


            _productPage
                .WaitForAddToCartCompletion();


            TestContext.Progress.WriteLine(
                "STEP 14 PASSED - Add to Cart clicked."
            );


            // ========================================================
            // STEP 15: VERIFY CART COUNT
            // ========================================================

            int cartCount =
                _cartPage.GetCartCount();


            Assert.That(
                cartCount,
                Is.EqualTo(
                    selectedQuantity
                ),
                $"Expected cart count " +
                $"{selectedQuantity}, " +
                $"but actual cart count was {cartCount}."
            );


            TestContext.Progress.WriteLine(
                $"STEP 15 PASSED - Cart count verified: " +
                $"{cartCount}."
            );


            // ========================================================
            // STEP 16: OPEN CART
            // ========================================================

            _cartPage.OpenCart();


            TestContext.Progress.WriteLine(
                "STEP 16 PASSED - Cart opened."
            );


            // ========================================================
            // STEP 17: VERIFY QUANTITY INSIDE CART
            // ========================================================

            int quantityInCart =
                _cartPage
                    .GetProductQuantityInCart();


            Assert.That(
                quantityInCart,
                Is.EqualTo(
                    selectedQuantity
                ),
                $"Expected quantity in cart: " +
                $"{selectedQuantity}. " +
                $"Actual quantity: {quantityInCart}."
            );


            TestContext.Progress.WriteLine(
                $"STEP 17 PASSED - Quantity in cart " +
                $"verified: {quantityInCart}."
            );


            // ========================================================
            // FINAL OUTPUT
            // ========================================================

            TestContext.Progress.WriteLine(
                "============================================"
            );


            TestContext.Progress.WriteLine(
                "AMAZON UI E2E TEST PASSED SUCCESSFULLY"
            );


            TestContext.Progress.WriteLine(
                $"Product: {product.ProductTitle}"
            );


            TestContext.Progress.WriteLine(
                $"Page Number: {product.PageNumber}"
            );


            TestContext.Progress.WriteLine(
                $"Listing Price: {product.ListingPrice}"
            );


            TestContext.Progress.WriteLine(
                $"Product Page Price: {productPagePrice}"
            );


            TestContext.Progress.WriteLine(
                $"Selected Quantity: {selectedQuantity}"
            );


            TestContext.Progress.WriteLine(
                $"Cart Count: {cartCount}"
            );


            TestContext.Progress.WriteLine(
                $"Quantity In Cart: {quantityInCart}"
            );


            TestContext.Progress.WriteLine(
                "============================================"
            );
        }


        // ============================================================
        // NORMALIZE PRICE FOR COMPARISON
        // ============================================================

        private static string NormalizePrice(
            string price
        )
        {
            if (string.IsNullOrWhiteSpace(price))
            {
                return string.Empty;
            }


            Match match =
                Regex.Match(
                    price.Replace(",", ""),
                    @"\d+(?:\.\d{1,2})?"
                );


            if (!match.Success)
            {
                return string.Empty;
            }


            if (
                decimal.TryParse(
                    match.Value,
                    System.Globalization
                        .NumberStyles.Any,
                    System.Globalization
                        .CultureInfo.InvariantCulture,
                    out decimal numericPrice
                )
            )
            {
                return numericPrice.ToString(
                    "0.00",
                    System.Globalization
                        .CultureInfo.InvariantCulture
                );
            }


            return string.Empty;
        }


        // ============================================================
        // TEARDOWN
        // ============================================================

        [TearDown]
        public void TearDown()
        {
            if (_driver != null)
            {
                _driver.Quit();

                _driver.Dispose();
            }
        }
    }
}