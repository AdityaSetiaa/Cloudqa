using OpenQA.Selenium;

namespace CloudQATests.Pages
{
    public class PracticalFormPage
    {
        private readonly IWebDriver driver;

        public PracticalFormPage(IWebDriver driver)
        {
            this.driver = driver;
        }

        private IWebElement InputByLabel(string label) =>
            driver.FindElement(By.XPath($"//label[contains(text(), '{label}')]/following::input[1]"));

        private IWebElement OptionByText(string text) =>
            driver.FindElement(By.XPath($"//*[text()[normalize-space()='{text}']]"));

        public void EnterFirstName(string name) =>
            InputByLabel("First Name").SendKeys(name);

        public string GetFirstNameValue() =>
            InputByLabel("First Name").GetAttribute("value");

        public void SelectGender(string gender) =>
            OptionByText(gender).Click();

        public void SelectHobby(string hobby) =>
            OptionByText(hobby).Click();
    }
}
