using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace UIAndAPI_Automation.UI.Pages
{
    public class AmazonHomePage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

               
        private const string AmazonUrl =
            "https://www.amazon.com/";

             
      
        public AmazonHomePage(
            IWebDriver driver)
        {
            _driver = driver;


            _wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(20)
            );
        }


        //=========================================================

        private By SearchBox =>
            By.Id(
                "twotabsearchtextbox"
            );


        private By SearchButton =>
            By.Id(
                "nav-search-submit-button"
            );


        // ============================================================
        
        // NAVIGATE TO AMAZON
        // ============================================================

        public void NavigateToAmazon()
        {
            _driver.Navigate()
                .GoToUrl(AmazonUrl);
        }


       
        
        // SEARCH FOR PRODUCT
        // ============================================================

        public void SearchForProduct(
            string searchText)
        {
            IWebElement searchBox =
                _wait.Until(driver =>
                {
                    try
                    {
                        var element =
                            driver.FindElement(
                                SearchBox
                            );


                        return element.Displayed &&
                               element.Enabled
                            ? element
                            : null;
                    }
                    catch (
                        NoSuchElementException)
                    {
                        return null;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return null;
                    }
                });


            searchBox.Clear();


            searchBox.SendKeys(
                searchText
            );


            IWebElement searchButton =
                _wait.Until(driver =>
                {
                    try
                    {
                        var element =
                            driver.FindElement(
                                SearchButton
                            );


                        return element.Displayed &&
                               element.Enabled
                            ? element
                            : null;
                    }
                    catch (
                        NoSuchElementException)
                    {
                        return null;
                    }
                    catch (
                        StaleElementReferenceException)
                    {
                        return null;
                    }
                });


            searchButton.Click();


            
            _wait.Until(driver =>
                driver.Url.Contains("k=")
            );
        }
    }
}