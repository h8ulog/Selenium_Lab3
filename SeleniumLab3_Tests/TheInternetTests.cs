using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SeleniumLab3_Tests
{
    public class TheInternetTests : IDisposable
    {
        private const string BaseUrl = "https://the-internet.herokuapp.com";
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public TheInternetTests()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
            _wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        [Fact]
        public void AddRemoveElements_AddAndDeleteButtons_UpdatesElementsCount()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/add_remove_elements/");

            var initialDeleteButtons = _driver.FindElements(By.CssSelector(".added-manually"));
            Assert.Empty(initialDeleteButtons);

            var addButton = _driver.FindElement(By.CssSelector("button[onclick='addElement()']"));
            addButton.Click();
            addButton.Click();

            var addedButtons = _driver.FindElements(By.CssSelector(".added-manually"));
            Assert.Equal(2, addedButtons.Count);

            addedButtons[0].Click();
            var remainingButtons = _driver.FindElements(By.CssSelector(".added-manually"));
            Assert.Single(remainingButtons);
        }

        [Fact]
        public void Checkboxes_ToggleStates_UpdatesSelectionCorrectly()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/checkboxes");

            var checkboxes = _driver.FindElements(By.CssSelector("#checkboxes input[type='checkbox']"));
            Assert.Equal(2, checkboxes.Count);
            Assert.False(checkboxes[0].Selected);
            Assert.True(checkboxes[1].Selected);

            checkboxes[0].Click();
            checkboxes[1].Click();

            Assert.True(checkboxes[0].Selected);
            Assert.False(checkboxes[1].Selected);
        }

        [Fact]
        public void Dropdown_SelectOptions_UpdatesSelectedItem()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/dropdown");

            var dropdownElement = _driver.FindElement(By.Id("dropdown"));
            var select = new SelectElement(dropdownElement);

            select.SelectByValue("1");
            Assert.Equal("Option 1", select.SelectedOption.Text);

            select.SelectByText("Option 2");
            Assert.Equal("2", select.SelectedOption.GetDomAttribute("value"));
        }

        [Fact]
        public void Inputs_EnterNumbersAndLetters_AcceptsOnlyNumericValue()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/inputs");

            var input = _driver.FindElement(By.CssSelector("input[type='number']"));
            input.SendKeys("12345");
            Assert.Equal("12345", input.GetDomProperty("value"));

            input.Clear();
            input.SendKeys("abc");
            Assert.Equal(string.Empty, input.GetDomProperty("value"));
        }

        [Fact]
        public void StatusCodes_OpenCodes200And404_DisplaysExpectedText()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/status_codes");

            _driver.FindElement(By.LinkText("200")).Click();
            var content200 = _wait.Until(d => d.FindElement(By.CssSelector("#content p"))).Text;
            Assert.Contains("200 status code", content200);

            _driver.Navigate().Back();

            _wait.Until(d => d.FindElement(By.LinkText("404"))).Click();
            var content404 = _wait.Until(d => d.FindElement(By.CssSelector("#content p"))).Text;
            Assert.Contains("404 status code", content404);
        }

        [Fact]
        public void DynamicControls_RemoveCheckboxAndEnableInput_UpdatesDomState()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/dynamic_controls");

            var removeButton = _driver.FindElement(By.CssSelector("#checkbox-example button"));
            removeButton.Click();

            var goneMessage = _wait.Until(d =>
            {
                var elements = d.FindElements(By.Id("message"));
                return elements.Count > 0 && elements[0].Displayed && elements[0].Text.Contains("It's gone!")
                    ? elements[0].Text
                    : null;
            });
            Assert.Equal("It's gone!", goneMessage);
            Assert.Empty(_driver.FindElements(By.Id("checkbox")));

            var enableButton = _driver.FindElement(By.CssSelector("#input-example button"));
            enableButton.Click();

            var enabledMessage = _wait.Until(d =>
            {
                var inputField = d.FindElement(By.CssSelector("#input-example input[type='text']"));
                var messages = d.FindElements(By.Id("message"));
                return inputField.Enabled && messages.Count > 0 && messages[0].Displayed && messages[0].Text.Contains("It's enabled!")
                    ? messages[0].Text
                    : null;
            });
            Assert.Equal("It's enabled!", enabledMessage);
            Assert.True(_driver.FindElement(By.CssSelector("#input-example input[type='text']")).Enabled);
        }

        [Fact]
        public void FileUpload_UploadTemporaryFile_ShowsUploadedFileName()
        {
            var fileName = "selenium_test_upload.txt";
            var tempFilePath = Path.Combine(Path.GetTempPath(), fileName);
            File.WriteAllText(tempFilePath, "Selenium WebDriver file upload verification.");

            try
            {
                _driver.Navigate().GoToUrl($"{BaseUrl}/upload");

                _driver.FindElement(By.Id("file-upload")).SendKeys(tempFilePath);
                _driver.FindElement(By.Id("file-submit")).Click();

                var heading = _wait.Until(d => d.FindElement(By.TagName("h3"))).Text;
                var uploadedFiles = _driver.FindElement(By.Id("uploaded-files")).Text.Trim();

                Assert.Equal("File Uploaded!", heading);
                Assert.Equal(fileName, uploadedFiles);
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }

        [Fact]
        public void JavaScriptAlerts_AcceptAlertDismissConfirmAndEnterPrompt_UpdatesResult()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/javascript_alerts");

            _driver.FindElement(By.CssSelector("button[onclick='jsAlert()']")).Click();
            var alert = _wait.Until(d => d.SwitchTo().Alert());
            alert.Accept();
            Assert.Equal("You successfully clicked an alert", _driver.FindElement(By.Id("result")).Text);

            _driver.FindElement(By.CssSelector("button[onclick='jsConfirm()']")).Click();
            var confirm = _wait.Until(d => d.SwitchTo().Alert());
            confirm.Dismiss();
            Assert.Equal("You clicked: Cancel", _driver.FindElement(By.Id("result")).Text);

            const string promptText = "KPI Test";
            _driver.FindElement(By.CssSelector("button[onclick='jsPrompt()']")).Click();
            var prompt = _wait.Until(d => d.SwitchTo().Alert());
            prompt.SendKeys(promptText);
            prompt.Accept();
            Assert.Equal($"You entered: {promptText}", _driver.FindElement(By.Id("result")).Text);
        }

        [Fact]
        public void MultipleWindows_ClickHereLink_OpensNewWindowWithExpectedHeading()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/windows");

            var originalWindow = _driver.CurrentWindowHandle;
            _driver.FindElement(By.LinkText("Click Here")).Click();

            _wait.Until(d => d.WindowHandles.Count == 2);

            var newWindow = _driver.WindowHandles.First(h => h != originalWindow);
            _driver.SwitchTo().Window(newWindow);

            var newWindowHeading = _wait.Until(d => d.FindElement(By.TagName("h3"))).Text;
            Assert.Equal("New Window", newWindowHeading);

            _driver.Close();
            _driver.SwitchTo().Window(originalWindow);
            Assert.Single(_driver.WindowHandles);
        }

        [Fact]
        public void NotificationMessages_ClickHereLink_DisplaysExpectedNotification()
        {
            _driver.Navigate().GoToUrl($"{BaseUrl}/notification_message_rendered");

            _driver.FindElement(By.LinkText("Click here")).Click();

            var flashText = _wait.Until(d =>
            {
                var elements = d.FindElements(By.Id("flash"));
                return elements.Count > 0 && elements[0].Displayed ? elements[0].Text : null;
            });

            Assert.NotNull(flashText);
            var isValidMessage =
                flashText.Contains("Action successful") ||
                flashText.Contains("Action unsuccesful");
            Assert.True(isValidMessage, $"Unexpected notification message: {flashText}");
        }
    }
}
