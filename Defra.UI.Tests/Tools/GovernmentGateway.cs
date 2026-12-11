using Defra.UI.Tests.Contracts;
using Defra.UI.Tests.Configuration;
using Defra.UI.Tests.Data.Users;
using Defra.UI.Tests.HelperMethods;
using Defra.UI.Tests.Pages.AP.Interfaces;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using System.Collections.Generic;

namespace Defra.UI.Tests.Tools
{
    public sealed class GovernmentGateway
    {
        private static GovernmentGateway _instance;
        private static ScenarioContext _instanceScenarioContext;
        private static readonly object _lock = new object();

        private LoginDetails _cachedValue;
        private bool _isMethodCalled = false;
        private readonly Dictionary<string, LoginDetails> _fileUserDetailsCache = new(StringComparer.OrdinalIgnoreCase);

        private ScenarioContext? _scenarioContext;
        private IObjectContainer _objectContainer;
        private ISignInPage? signin => _objectContainer.IsRegistered<ISignInPage>() ? _objectContainer.Resolve<ISignInPage>() : null;
        private IEmailSignUpPage? emailSignUpPage => _objectContainer.IsRegistered<IEmailSignUpPage>() ? _objectContainer.Resolve<IEmailSignUpPage>() : null;
        private IGovernmentGatewayTypePage? governmentGatewayTypePage => _objectContainer.IsRegistered<IGovernmentGatewayTypePage>() ? _objectContainer.Resolve<IGovernmentGatewayTypePage>() : null;
        private IHomePage? homePage => _objectContainer.IsRegistered<IHomePage>() ? _objectContainer.Resolve<IHomePage>() : null;
        private IWebDriver? _driver => _objectContainer.IsRegistered<IWebDriver>() ? _objectContainer.Resolve<IWebDriver>() : null;
        private IUrlBuilder? urlBuilder => _objectContainer.IsRegistered<IUrlBuilder>() ? _objectContainer.Resolve<IUrlBuilder>() : null;
        private ILandingPage? landingPage => _objectContainer.IsRegistered<ILandingPage>() ? _objectContainer.Resolve<ILandingPage>() : null;
        private IFetchCodeFromEmail? fetchCodeFromEmail => _objectContainer.IsRegistered<IFetchCodeFromEmail>() ? _objectContainer.Resolve<IFetchCodeFromEmail>() : null;
        private IUserObject? userObject => _objectContainer.IsRegistered<IUserObject>() ? _objectContainer.Resolve<IUserObject>() : null;

        private GovernmentGateway(IObjectContainer objectContainer)
        {
            _objectContainer = objectContainer;
            _scenarioContext = objectContainer.Resolve<ScenarioContext>();
        }

        public static void Initialize(IObjectContainer objectContainer)
        {
            var isUniqueGGIDPerTest = ConfigSetup.BaseConfiguration.TestConfiguration.IsUniqueGGIDPerTest;

            if (isUniqueGGIDPerTest)
            {
                // Create a new GovernmentGateway (and therefore a new GGID) once per scenario.
                var scenarioContext = objectContainer.Resolve<ScenarioContext>();

                if (_instance == null || !ReferenceEquals(_instanceScenarioContext, scenarioContext))
                {
                    lock (_lock)
                    {
                        if (_instance == null || !ReferenceEquals(_instanceScenarioContext, scenarioContext))
                        {
                            _instance = new GovernmentGateway(objectContainer);
                            _instanceScenarioContext = scenarioContext;
                        }
                    }
                }
            }
            else
            {
                // Create a single GovernmentGateway (and therefore a single GGID) for the entire run.
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new GovernmentGateway(objectContainer);
                        }
                    }
                }
            }
        }

        public static GovernmentGateway Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("GovernmentGateway not initialized.");

                return _instance;
            }
        }

        public LoginDetails GetUserDetails()
        {
            if (!_isMethodCalled)
            {
                lock (_lock)
                {
                    if (!_isMethodCalled)
                    {
                        _cachedValue = GenerateID().GetAwaiter().GetResult();
                        _isMethodCalled = true;
                    }
                }
            }
            return _cachedValue;
        }

        public LoginDetails GetUserDetailsFromFile(string checker = "")
        {
            var checkerKey = checker ?? string.Empty;

            lock (_lock)
            {
                if (_fileUserDetailsCache.TryGetValue(checkerKey, out var cachedUserDetails))
                {
                    return cachedUserDetails;
                }

                var user = userObject?.GetUser("AP", checker);

                var loginDetails = new LoginDetails
                {
                    GovernmentGatewayID = user?.UserName,
                    Secret = user?.Credential,
                };

                _fileUserDetailsCache[checkerKey] = loginDetails;

                return loginDetails;
            }
        }

        public class MailAccount
        {
            public string EmailAddress { get; set; }
            public string Token { get; set; }
            public string Password { get; set; }
        }

        private async Task<LoginDetails> GenerateID()
        {
            var url = urlBuilder?.Default().BuildApp();
            _driver?.Navigate().GoToUrl(url);

            landingPage?.EnterPasswordAndClick();

            governmentGatewayTypePage?.SelectLoginType("Sign in with Government Gateway");
            governmentGatewayTypePage?.ClickContinueButton();

            signin?.ClickCreateSignInDetailsLink();

            var mailAccount = await fetchCodeFromEmail.CreateAccount();

            var emailText = mailAccount.EmailAddress.Split('@')[0];
            var emailAddress = mailAccount.EmailAddress;
            var emailKey = "G0vernmen+";

            emailSignUpPage?.EnterEmailAddress(emailAddress);
            Thread.Sleep(3000);
            emailSignUpPage?.ClickContinueButton();

            var code = await fetchCodeFromEmail.GetCodeFromEmail(mailAccount.Token);

            emailSignUpPage?.EnterConfirmationCode(code);
            emailSignUpPage?.ClickContinueButton();
            _driver.Wait(5);
            emailSignUpPage?.ClickContinueButton();

            emailSignUpPage?.EnterFullName("Pets Automation");
            emailSignUpPage?.ClickContinueButton();

            emailSignUpPage?.EnterThePassword(emailKey);
            emailSignUpPage?.ClickContinueButton();

            var ggid = emailSignUpPage?.GetGGID();
            Assert.IsNotEmpty(ggid);

            emailSignUpPage?.ClickContinueButton();

            _driver.Wait(2);
            emailSignUpPage?.ClickContinueButton();
            _driver.Wait(2);
            emailSignUpPage?.ClickContinueButton();
            _driver.Wait(2);
            emailSignUpPage?.ClickContinueButton();

            emailSignUpPage?.SelectIndividualUser();
            emailSignUpPage?.ClickContinueButton();

            emailSignUpPage?.EnterFirstAndLastName("Pets", "Automation");
            emailSignUpPage?.ClickContinueButton();

            emailSignUpPage?.EnterTelephoneNumber("07539928765");
            emailSignUpPage?.ClickContinueButton();

            //Commented because there is a existing open bug for postcode lookup
            //emailSignUpPage?.EnterPostCode("OX1 1AF");
            //emailSignUpPage?.ClickContinueButton();
            //emailSignUpPage?.SelectAddress();
            //emailSignUpPage?.ClickContinueButton();

            //Added the below 2 lines to enter the address manaually when postcode lookup doesn't fetch results
            emailSignUpPage?.ClickEnterTheAddressManually();
            emailSignUpPage?.EnterTheAddressManually();

            emailSignUpPage?.EnterMemorableWordAndHint("OpsPetsTesting", "OpsPetsTesting");
            emailSignUpPage?.ClickContinueButton();
            _driver.Wait(2);
            emailSignUpPage?.ClickContinueButton();

            _driver.Wait(10);
            Assert.True(homePage?.IsPageLoaded(), "Apply for a pet travel document not loaded");
            Assert.True(signin?.IsSignedOut(), "Not able to sign out");

            return new LoginDetails
            {
                EmailText = emailText,
                EmailAddress = emailAddress,
                MailToken = mailAccount.Token,
                ConfirmationCode = code,
                GovernmentGatewayID = ggid,
                Secret = emailKey
            };
        }
    }
}
