using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;


namespace NewTestProject.Pages
{
    public class MainPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public MainPage(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver;
            this.wait = wait;
        }

        private IWebElement SearchBox => driver.FindElement(By.Id("lookup"));

        private IWebElement btnSubmit => driver.FindElement(By.XPath("//button[@type='submit']"));

        public void Search(string searchText)
        {
            wait.Until(d => SearchBox.Displayed);

            SearchBox.SendKeys(searchText);
            btnSubmit.Click();
        }

        public string GetTitle()
        {
            return driver.Title;
        }
    }
}