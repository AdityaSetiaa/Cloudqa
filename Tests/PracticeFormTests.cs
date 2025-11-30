using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using CloudQATests.Pages;

namespace CloudQATests.Tests
{
    public class PracticeFormTests
    {
        private IWebDriver driver;
        private PracticalFormPage form;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            driver.Navigate().GoToUrl("https://app.cloudqa.io/home/AutomationPracticeForm");

            form = new PracticalFormPage(driver);
        }

        [Test]
        public void Test_FirstNameField()
        {
            form.EnterFirstName("user");
Assert.That(form.GetFirstNameValue(), Is.EqualTo("user"));
        }

        [Test]
        public void Test_Gender()
        {
            form.SelectGender("Male");
        }

        [Test]
        public void Test_Hobby()
        {
            form.SelectHobby("Reading");
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}
