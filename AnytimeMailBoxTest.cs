using NUnit.Framework;
using NewTestProject.Framework;
using NewTestProject.Pages;
using System;

namespace NewTestProject
{
    [TestFixture]
    public class AnytimeMailBoxTest : BaseTest
    {
        [Test]
        [TestCase("New York", true)]
        [TestCase("Ulaanbaatar", false)]
        public void SearchForCities(string cityName, bool isPositiveTest)
        {
            MainPage mainPage = new MainPage(driver, wait);
            SearchPage searchPage = new SearchPage(driver, wait);

            wait.Until(d => d.Title.Contains("Anytime Mailbox"));

            TestContext.Out.WriteLine("Page loaded: "+mainPage.GetTitle());

            mainPage.Search(cityName);

            TestContext.Out.WriteLine("Page loaded: " + searchPage.GetTitle());

            String searchResult = searchPage.SearchResult(isPositiveTest);

            if (isPositiveTest)
            {
                Assert.That(searchResult, Does.Contain("locations found"));
            } else
            {
                Assert.That(searchResult, Does.Contain("search again"));
            }
        }

        [Test]
        [TestCase("test@tester.com", "tester")]
        public void Login(string username, string password)
        {

            LoginPage loginPage = new LoginPage(driver, wait);

            driver.Navigate().GoToUrl("https://signup.anytimemailbox.com/login");
            wait.Until(d => d.Title.Contains("Login Anytime Mailbox"));

            loginPage.Login(username, password);

            Assert.That(loginPage.GetErrorMsg, Does.Match("Please verify you are human"));
        }
    }
}