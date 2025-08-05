using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;


namespace NewTestProject.Framework
{
    class SearchPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public SearchPage(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver;
            this.wait = wait;
        }

        private IWebElement SearchResults => driver.FindElement(By.XPath("//*[@class='location-count-display']"));

        private IWebElement InvSearchResults => driver.FindElement(By.Id("find-loc"));

        private IWebElement NoSearchResults => driver.FindElement(By.Id("alterr"));

        public String SearchResult(bool isResult)
        {

            if (isResult)
            {
                wait.Until(d => SearchResults.Displayed);
                return SearchResults.Text;
            } else 
            {       
                wait.Until(d => InvSearchResults.Displayed);
                return InvSearchResults.Text;
            }

        }

        public string GetTitle()
        {
            return driver.Title;
        }
    }
}
