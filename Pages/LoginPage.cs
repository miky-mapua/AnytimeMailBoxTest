using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace NewTestProject.Pages
{
    class LoginPage
    {
        private IWebDriver driver;
        private WebDriverWait wait;

        public LoginPage(IWebDriver driver, WebDriverWait wait)
        {
            this.driver = driver;
            this.wait = wait;
        }

        private IWebElement Email => driver.FindElement(By.Id("f_uid"));

        private IWebElement Password => driver.FindElement(By.Id("f_pwd"));

        private IWebElement btnLogin => driver.FindElement(By.XPath("//*[@id='main-form']//button[contains(@class,'login')]"));

        private IWebElement ErrorMsg => driver.FindElement(By.XPath("//*[@class='mtek-form-error']"));


        public void Login(String username, String password)
        {
            Email.SendKeys("username");
            Password.SendKeys("password");

            btnLogin.Click();

        }

        public string GetErrorMsg()
        {
            wait.Until(d => ErrorMsg.Displayed);
            return ErrorMsg.Text;
        }

        public string GetTitle()
        {
            return driver.Title;
        }
    }
}
