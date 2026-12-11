using AppForSEII.UIT.Shared;
using OpenQA.Selenium.Support.UI;

namespace AppForSEII.UIT.RefereeGroups
{
    public class CreateRefereeGroup_PO : PageObject
    {
        private readonly By _groupNameBy = By.Id("RefereeGroupName");
        private readonly By _descriptionBy = By.Id("RefereeGroupDescription");
        private readonly By _rulesBy = By.Id("RefereeGroupRules");
        private readonly By _validationErrorBy = By.Id("ValidationError");
        private readonly By _messageErrorBy = By.Id("MessageError");
        private readonly By _submitBy = By.Id("Submit");
        private readonly By _modifyRefereesBy = By.Id("ModifyReferees");

        public CreateRefereeGroup_PO(IWebDriver driver, ITestOutputHelper output)
            : base(driver, output) { }

        public void FillInRefereeGroupInfo(string name, string description, string rules)
        {
            WaitForBeingVisible(_groupNameBy);
            _driver.FindElement(_groupNameBy).SendKeys(name);
            _driver.FindElement(_descriptionBy).SendKeys(description);
            _driver.FindElement(_rulesBy).SendKeys(rules);
        }

        public void FillInRefereeAssignment(string refereeId, string role, string roleDescription)
        {
            var roleBy = By.Id($"role_{refereeId}");
            var roleDescriptionBy = By.Id($"roleDescription_{refereeId}");
            WaitForBeingVisible(roleBy);
            _driver.FindElement(roleBy).SendKeys(role);
            _driver.FindElement(roleDescriptionBy).SendKeys(roleDescription);
        }

        public void PressCreateRefereeGroup()
        {
            var submitButton = _driver.FindElement(_submitBy);
            ((IJavaScriptExecutor)_driver).ExecuteScript(
                "arguments[0].scrollIntoView({ block: 'start' }); window.scrollTo(0, document.documentElement.scrollHeight);",
                submitButton);
            new WebDriverWait(_driver, TimeSpan.FromSeconds(10)).Until(d =>
                (bool)((IJavaScriptExecutor)d).ExecuteScript(
                    "const button = arguments[0].getBoundingClientRect(); return button.top >= 0 && button.bottom <= window.innerHeight;",
                    d.FindElement(_submitBy)));
            WaitForBeingClickable(_submitBy);
            _driver.FindElement(_submitBy).Click();
        }

        public void PressModifyReferees()
        {
            WaitForBeingClickable(_modifyRefereesBy);
            _driver.FindElement(_modifyRefereesBy).Click();
            new WebDriverWait(_driver, TimeSpan.FromSeconds(30))
                .Until(d => d.Url.Contains("refereegroups/listrefereesforrefereegroup"));
        }

        public bool CheckValidationError(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElement(_validationErrorBy).Text.Contains(expectedError));
            return _driver.FindElement(_validationErrorBy).Text.Contains(expectedError);
        }

        public bool CheckErrorsCreatingRefereeGroup(string expectedError)
        {
            var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30));
            wait.Until(d => d.FindElement(_messageErrorBy).Text.Contains(expectedError));
            return _driver.FindElement(_messageErrorBy).Text.Contains(expectedError);
        }

    }
}
