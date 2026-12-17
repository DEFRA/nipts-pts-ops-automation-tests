using Defra.UI.Tests.Tools;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace Defra.UI.Tests.HelperMethods
{
    internal static class HelperMethods
    {
        public static void SelectFromDropdown(this IWebDriver driver, IWebElement Element, string value)
        {
            SelectElement dropDown = new SelectElement(Element);
            dropDown.SelectByValue(value);
        }

        private static void SelectFromDropdownJS(this IWebDriver driver, IWebElement Element, string value)
        {
            string script = $"const element = arguments[0]; element.value = '" + value + "'; element.dispatchEvent(new Event('change')); element.dispatchEvent(new Event('blur'));";
            ((IJavaScriptExecutor)driver).ExecuteScript($"{script}", Element);
        }

        public static void ClickRadioButton(this IWebDriver driver, string code)
        {
            IWebElement commLabel = driver.WaitForElement(By.XPath($"//label[contains(.,'{code}')]"));
            bool commRadioButton = commLabel.Text.Contains(code);
            if (commRadioButton)
            {
                var eleme = driver.FindElements(By.TagName("input"));
                eleme.LastOrDefault().Click();
            }
        }

        public static IReadOnlyCollection<IWebElement> GetRadioButtonChildElements(this IWebDriver driver, string code)
        {
            IReadOnlyCollection<IWebElement> commLabel = driver.WaitForElements(By.XPath($"//label[contains(.,'{code}')]"));
            return commLabel;
        }

        public static void ClickFirstRadioButton(this IWebDriver driver, string code)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(d => d.FindElement(By.XPath($"//label[contains(text(),'{code}')]")).Text.Contains(code));
        }

        public static void ClickRadioButtonOption(this IWebDriver driver, string radioOption)
        {
            IWebElement radioLabel = driver.WaitForElement(By.XPath($"//label[contains(.,'{radioOption}')]"));
            radioLabel.Click();
        }

        public static void ClearWebField(this IWebDriver driver, IWebElement Element)
        {
            while (!Element.GetAttribute("value").Equals("") | !Element.Text.Contains(""))
            {
                Element.SendKeys(Keys.Backspace);
            }
        }

        public static void ContinueButton(this IWebDriver driver)
        {
            By by = By.XPath("//button[normalize-space(text())='Continue']");
            By validationErrorBy = By.CssSelector(".govuk-error-summary, .govuk-error-message");
            var urlBeforeClick = driver.Url;
            //var element = driver.WaitForElement(by, true);

            try
            {
                var element = driver.FindElement(by);
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }
            catch (StaleElementReferenceException)
            {
                var element = driver.WaitForElement(by, true);
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }

            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d =>
                {
                    if (d.Url != urlBeforeClick)
                    {
                        return true;
                    }

                    return d.FindElements(by).Count == 0 || d.FindElements(validationErrorBy).Count > 0;
                });
            }
            catch (WebDriverTimeoutException)
            {
                if (driver.Url == urlBeforeClick && driver.FindElements(validationErrorBy).Count == 0)
                {
                    var buttons = driver.FindElements(by);
                    if (buttons.Count > 0)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", buttons[0]);
                    }
                }
            }
        }

        public static void ParhauButton(this IWebDriver driver)
        {
            By by = By.XPath("//button[normalize-space(text())='Parhau']");
            By validationErrorBy = By.CssSelector(".govuk-error-summary, .govuk-error-message");
            var urlBeforeClick = driver.Url;
            var element = driver.WaitForElement(by, true);

            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", element);
            }
            catch (StaleElementReferenceException)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", driver.FindElement(by));
            }

            try
            {
                new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d =>
                {
                    if (d.Url != urlBeforeClick)
                    {
                        return true;
                    }

                    return d.FindElements(by).Count == 0 || d.FindElements(validationErrorBy).Count > 0;
                });
            }
            catch (WebDriverTimeoutException)
            {
                if (driver.Url == urlBeforeClick && driver.FindElements(validationErrorBy).Count == 0)
                {
                    var buttons = driver.FindElements(by);
                    if (buttons.Count > 0)
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", buttons[0]);
                    }
                }
            }
        }
    }
}