using Capgemini.PowerApps.SpecFlowBindings.Configuration;
using Capgemini.PowerApps.SpecFlowBindings.Steps;
using Defra.Trade.Plants.SpecFlowBindings.Steps;
using Defra.UI.Tests.Tools;
using FluentAssertions;
using FluentAssertions.Execution;
using Microsoft.Dynamics365.UIAutomation.Browser;
using NUnit.Framework;
using OpenQA.Selenium;
using Reqnroll;
using Reqnroll.BoDi;
using System.ServiceModel.Channels;
using GridSteps = Capgemini.PowerApps.SpecFlowBindings.Steps.GridSteps;

namespace Defra.UI.Tests.Steps.AP
{
    [Binding]
    public class DynamicsBinding
    {
        private readonly IObjectContainer _objectContainer;
        private readonly ScenarioContext _scenarioContext;
        private IWebDriver _driver => _objectContainer.Resolve<IWebDriver>();

        public object SpecFlowBindingsSteps { get; private set; }

        public DynamicsBinding(IObjectContainer container, ScenarioContext scenarioContext)
        {
            _objectContainer = container;
            _scenarioContext = scenarioContext;
        }

        [When("I opens the application")]
        public void WhenIOpensTheApplication()
        {
            _driver.WaitForPageToLoad();

            GridSteps.WhenISwitchToTheViewInTheGrid("All PTD Applications");
            var referenceNumber = _scenarioContext.Get<string>("ReferenceNumber");
            if (referenceNumber != null)
                GridSteps.WhenISearchForInTheGrid(referenceNumber);
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            _driver.WaitForPageToLoad();
        }

        [Then("I get the PTD Reference Number and Store it")]
        public void ThenISavePTDReferenceNumber()
        {
            _scenarioContext.Add("PTDReferenceNumber", FormSteps.GetValueOfField("nipts_documentreference"));
        }

        [When("I assign the application to myself")]
        public void WhenIAssignTheApplicationToHimself()
        {
            _driver.WaitForPageToLoad();
            _driver.WaitForTransaction();
            _driver.WaitUntilAvailable(By.Id("mainContent"));
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Assign");
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.WhenIAssignToMeOnTheAssignDialog();
            _driver.WaitForTransaction();
        }

        [When("I Verify the Microchip Number in Microchip Verification Check")]
        public void WhenIVerifyMicrochipNumber()
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            SharedSteps.WaitForScriptProcessing();
            EntitySteps.ThenICanSeeAValueOfInTheField(_scenarioContext.Get<string>("MicrochipNumber"), "nipts_microchipnum", "numeric");
        }

        [Then("I verify the Application Language is {string}")]
        public void ThenIVerifyAppLanguageforWelsh(string applicationLanguage)
        {
            EntitySteps.ThenICanSeeAValueOfInTheField(applicationLanguage, "nipts_applicationlanguage", "text");
        }

        [When("I {string} the Microchip check")]
        public void WhenIPassOrFailTheMicrochipCheck(string MicrochipStatus)
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            SharedSteps.WaitForScriptProcessing();
            if (MicrochipStatus == "Fail")
            {
                EntitySteps.WhenIEnterInTheField("Nil Return", "nipts_failreason", "buttonset", "field", 1);
            }
            CommandSteps.ClickCommand(MicrochipStatus);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            FormSteps.ICanSeeAHeaderField("readonly", MicrochipStatus);
        }

        [When("I {string} the Evidence check")]
        public void WhenIPassOrFailTheEvidenceCheck(string Status)
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(1);
            SharedSteps.WaitForScriptProcessing();
            if (Status == "Fail")
            {
                EntitySteps.WhenIEnterInTheField("Nil Return", "nipts_failreason", "optionset", "field", 1);
            }
            CommandSteps.ClickCommand(Status);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            FormSteps.ICanSeeAHeaderField("readonly", Status);
        }

        [When("I {string} the Microchip check with {string} reason")]
        public void WhenIFailTheMicrochipCheckWithOtherReason(string status, string reason)
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            SharedSteps.WaitForScriptProcessing();
            EntitySteps.WhenIEnterInTheField(reason, "nipts_failreason", "buttonset", "field");
            EntitySteps.WhenIEnterInTheField("Other", "nipts_otherreason", "text", "field");
            CommandSteps.ClickCommand(status);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
        }

        [Then("I verify Other Fail reason is not populated")]
        public void ThenIVerifyOtherFailReasonIsNotPopulated()
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            SharedSteps.WaitForScriptProcessing();
            EntitySteps.ThenICanNotSeeTheField("nipts_otherreason");
        }

        [Then("I verify Other Reason is not populated")]
        public void ThenIVerifyOtherReasonIsNotPopulated()
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Revoke");
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            ThenTheStatusIsChangedTo("Revoke Pending");
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            EntitySteps.WhenIEnterInTheField("Other", "nipts_reasonforrevocation", "buttonset", "field");
            EntitySteps.WhenIEnterInTheField("Other Reason", "nipts_otherrevocationreason", "text", "field");
            EntitySteps.WhenIEnterInTheField("Other", "nipts_reasonforrevocation", "buttonset", "field");
            _driver.WaitForPageToLoad();
            EntitySteps.ThenICanNotSeeTheField("nipts_otherrevocationreason");
        }

        [Then("I verify the '(.*)' Fail reason")]
        public void ThenIVerifyTheFailReason(string reason)
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(reason, "nipts_failreason", "input", "field", "");
        }

        [When("I go back")]
        public void WhenIGoBack()
        {
            CommandSteps.WhenIgoBack();
            _driver.WaitForPageToLoad();
            _driver.WaitForTransaction();
        }

        [When("I mark the application to '(.*)'")]
        [When("I '(.*)' the application")]
        public void WhenIAuthoriseTheApplication(string status)
        {
            CommandSteps.ClickCommand(status);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
        }

        [When("I '(.*)' the application with reason '(.*)'")]
        public void WhenITheApplication(string status, string reason)
        {
            if (status.ToUpper().Equals("REJECT"))
            {
                RejectApplication(status, reason);
            }
            else if (status.ToUpper().Equals("REVOKE"))
            {
                RevokeApplication(status, reason);
            }
        }

        private void RejectApplication(string status, string reason)
        {
            EntitySteps.ISelectTab("General");
            EntitySteps.WhenIEnterInTheField(reason, "nipts_reasonforrejection", "text", "field", 1);
            CommandSteps.ClickCommand(status);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            SharedSteps.WaitForScriptProcessing();
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(reason, "nipts_reasonforrejection", "text", "field", "");
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(Utils.GetCurrentTime().ToString("dd/MM/yyyy"), "nipts_daterejected", "inputdatetime", "field", "");
        }

        [Then(@"The reason for rejection is updated as '(.*)'")]
        private void VerifyReasonforRejection(string reason)
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(reason, "nipts_reasonforrejection", "text", "field", "");
        }

        [Then("the reason for revocation is updated as '(.*)'")]
        public void ThenTheReasonForRevocationIsUpdatedAs(string reason)
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(reason, "nipts_reasonforrevocation", "input", "field", "");
        }

        [Then("the status is '(.*)'")]
        [Then("the status is '(.*)' and readonly")]
        [Then("the Owner is '(.*)' and readonly")]
        [Then("the status is changed to '(.*)'")]
        public void ThenTheStatusIsChangedTo(string status)
        {
            Thread.Sleep(5000);
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            FormSteps.ICanSeeAHeaderField("readonly", status);
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            _driver.WaitForTransaction();
        }

        public void RevokeApplication(string status, string reason)
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand(status);
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            ThenTheStatusIsChangedTo("Revoke Pending");
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            ThenICanOrCannotSeeButton("Cannot", "Authorise");
            ThenICanOrCannotSeeButton("Cannot", "Reject");
            if (reason.ToUpper().StartsWith("OTHER"))
            {
                string[] OtherReason = reason.Split(':');
                EntitySteps.WhenIEnterInTheField(OtherReason[0], "nipts_reasonforrevocation", "buttonset", "field");
                EntitySteps.WhenIEnterInTheField(OtherReason[1], "nipts_otherrevocationreason", "text", "field");
                RevokeandVerifyTheRevocationFields(OtherReason[0]);
                ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(OtherReason[1], "nipts_otherrevocationreason", "text", "field", "");
            }
            else
            {
                EntitySteps.WhenIEnterInTheField(reason, "nipts_reasonforrevocation", "buttonset", "field", 1);
                EntitySteps.ThenICanNotSeeTheField("nipts_otherrevocationreason");
                RevokeandVerifyTheRevocationFields(reason);
            }
        }

        private void RevokeandVerifyTheRevocationFields(string reason)
        {
            CommandSteps.ClickCommand("Revoke");
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            //EntitySteps.WhenIEnterInTheField(reason, "nipts_reasonforrevocation", "buttonset", "field", 2);

            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(reason, "nipts_reasonforrevocation", "input", "field", "");
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(Utils.GetCurrentTime().ToString("dd/MM/yyyy"), "nipts_daterevoked", "inputdatetime", "field", "");
        }

        [Then("I {string} see Duplicate Microchip Notification")]
        public void ThenISeeDuplicateMicroChipNotification(string doOrDont)
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            if (doOrDont.ToUpper().Equals("DO"))
            {
                EntitySteps.ThenICanSeeAnInfoFormNotificationStating("Duplicate Microchip Number Identified.");
            }
            else if (doOrDont.ToUpper().Equals("DONT"))
            {
                EntitySteps.ThenICannotSeeAnInfoFormNotificationStating("Duplicate Microchip Number Identified.");
            }
        }

        [When("I assign the application to '(.*)' another user")]
        public void WhenIAssignTheApplicationToAnotherUser(string user)
        {
            var formContext = _driver.WaitUntilAvailable(By.Id("mainContent"));
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Assign");
            Capgemini.PowerApps.SpecFlowBindings.Steps.DialogSteps.WhenIAssignToANamedOnTheAssignDialog(Microsoft.Dynamics365.UIAutomation.Api.UCI.Dialogs.AssignTo.User, user);
            _driver.WaitForPageToLoad();
            FormSteps.RecordIsOwnedBy(user);
        }

        [Then("the Record Owner By '(.*)'")]
        public void WhenTheRecordOwnerBy(string user)
         {
            if (user.ToUpper().Equals("CURRENT USER"))
            {
                FormSteps.RecordIsOwnedBy(TestConfiguration.CurrentUsers.FirstOrDefault().Value.Alias);
            }
        }

        [When("I add notes as '(.*)' and '(.*)'")]
        public void WhenIAddNotesAsAnd(string title, string body)
        {
            TimelineSteps.WhenIAddANoteToTheTimeline(title, body);
        }

        [Then("I '(.*)' see '(.*)' button")]
        public void ThenICanOrCannotSeeButton(string CanOrCannot, string commandName)
        {
            if (CanOrCannot.ToUpper().Equals("CANNOT"))
            {
                CommandBarSteps.ThenICanNotSeeTheCommand(commandName);
            }
            else if (CanOrCannot.ToUpper().Equals("CAN"))
            {
                CommandBarSteps.ThenICanSeeTheCommand(commandName);
            }
        }

        [Then("an error is displayed next to the '(.*)' field that states '(.*)'")]
        public void ThenAnErrorIsDisplayedNextToTheFieldThatStates(string field, string expectedText)
        {
            _driver.SwitchTo().DefaultContent();
            var errorBox = _driver.FindElement(By.XPath($"//span[@data-id='{field}-error-message']"));

            errorBox.Text.Should().Contain(expectedText);
        }

        [Then("I cannot edit the field '(.*)'")]
        public void ThenICannotEditTheField(string fieldNames)
        {
            string[] fieldName = fieldNames.Split(':');
            foreach (string field in fieldName)
                switch (field.ToUpper())
                {
                    case "TOWN":
                        FormSteps.ThenICanNotEditTheField("nipts_ownertown");
                        break;
                    case "PET NAME":
                        FormSteps.ThenICanNotEditTheField("nipts_petname");
                        break;
                    case "SPECIES":
                        FormSteps.ThenICanNotEditTheField("nipts_petspecies");
                        break;
                    case "BREED":
                        FormSteps.ThenICanNotEditTheField("nipts_petbreed");
                        break;
                    case "ADDITIONAL BREED DETAILS":
                        FormSteps.ThenICanNotEditTheField("nipts_petbreeddetails");
                        break;
                    case "SEX":
                        FormSteps.ThenICanNotEditTheField("nipts_petsex");
                        break;
                    case "ANIMALSEX":
                        FormSteps.ThenICanNotEditTheField("nipts_animalsex");
                        break;
                    case "DATE OF BIRTH":
                        FormSteps.ThenICanNotEditTheField("nipts_petdob");
                        break;
                    case "APPROX AGE":
                        FormSteps.ThenICanNotEditTheField("nipts_petapproxage");
                        break;
                    case "COLOUR":
                        FormSteps.ThenICanNotEditTheField("nipts_petcolour");
                        break;
                    case "COLOURID":
                        FormSteps.ThenICanNotEditTheField("nipts_petcolourid");
                        break;
                    case "OTHER COLOUR":
                        FormSteps.ThenICanNotEditTheField("nipts_petothercolour");
                        break;
                    case "UNIQUE FEATURES":
                        FormSteps.ThenICanNotEditTheField("nipts_petuniquefeatures");
                        break;
                    case "MICROCHIP NUMBER":
                        FormSteps.ThenICanNotEditTheField("nipts_microchipnum");
                        break;
                    case "MICROCHIPPED DATE":
                        FormSteps.ThenICanNotEditTheField("nipts_microchippeddate");
                        break;
                    case "OWNER TYPE":
                        FormSteps.ThenICanNotEditTheField("nipts_ownertype");
                        break;
                    case "CHARITY NAME":
                        FormSteps.ThenICanNotEditTheField("nipts_charityname");
                        break;
                    case "ADDRESS LINE 1":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline1");
                        break;
                    case "ADDRESS LINE 2":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline2");
                        break;
                    case "ADDRESS LINE 3":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline3");
                        break;
                    case "POSTCODE":
                        FormSteps.ThenICanNotEditTheField("nipts_ownerpostcode");
                        break;
                    case "NAME":
                        FormSteps.ThenICanNotEditTheField("nipts_ownername");
                        break;
                    case "EMAIL":
                        FormSteps.ThenICanNotEditTheField("nipts_owneremail");
                        break;
                    case "COUNTY":
                        FormSteps.ThenICanNotEditTheField("nipts_ownercounty");
                        break;
                    case "PHONE":
                        FormSteps.ThenICanNotEditTheField("nipts_ownerphone");
                        break;
                    case "APPLICANT NAME":
                        FormSteps.ThenICanNotEditTheField("nipts_ownername"); //nipts_offlineapplicantname
                        break;
                    case "APPLICANT EMAIL":
                        FormSteps.ThenICanNotEditTheField("nipts_owneremail"); //nipts_offlineemail
                        break;
                    case "APPLICANT ADDRESS LINE 1":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline1"); //nipts_offlineaddressline1
                        break;
                    case "APPLICANT ADDRESS LINE 2":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline2"); //nipts_offlineaddressline2
                        break;
                    case "APPLICANT ADDRESS LINE 3":
                        FormSteps.ThenICanNotEditTheField("nipts_owneraddressline3");//nipts_offlineaddressline3
                        break;
                    case "APPLICANT TOWN":
                        FormSteps.ThenICanNotEditTheField("nipts_ownertown");//nipts_offlinetown
                        break;
                    case "APPLICANT POSTCODE":
                        FormSteps.ThenICanNotEditTheField("nipts_ownerpostcode"); //nipts_offlinepostcode
                        break;
                    case "APPLICANT COUNTY":
                        FormSteps.ThenICanNotEditTheField("nipts_ownercounty"); //nipts_offlinecounty
                        break;
                    case "APPLICANT PHONE":
                        FormSteps.ThenICanNotEditTheField("nipts_ownerphone"); //nipts_offlinephone
                        break;
                    case "FIRST NAME":
                        FormSteps.ThenICanNotEditTheField("firstname");
                        break;
                    case "MIDDLE NAME":
                        FormSteps.ThenICanNotEditTheField("middlename");
                        break;
                    case "LAST NAME":
                        FormSteps.ThenICanNotEditTheField("lastname");
                        break;
                    case "PRINCIPAL EMAIL ADDRESS":
                        FormSteps.ThenICanNotEditTheField("emailaddress1");
                        break;
                    case "PRINCIPAL PHONE":
                        FormSteps.ThenICanNotEditTheField("telephone1");
                        break;
                    case "PREFERRED METHOD OF CONTACT":
                        FormSteps.ThenICanNotEditTheField("preferredcontactmethodcode");
                        break;
                    case "TITLE/SALUTATION":
                        FormSteps.ThenICanNotEditTheField("defra_title");
                        break;
                    case "BUILDING NUMBER":
                        FormSteps.ThenICanNotEditTheField("defra_addrcorbuildingnumber");
                        break;
                    case "BUILDING NAME":
                        FormSteps.ThenICanNotEditTheField("defra_addrcorbuildingname");
                        break;
                    case "STREET":
                        FormSteps.ThenICanNotEditTheField("defra_addrcorstreet");
                        break;
                    case "CONTACT TOWN":
                        FormSteps.ThenICanNotEditTheField("defra_addrcortown");
                        break;
                    case "CONTACT COUNTY":
                        FormSteps.ThenICanNotEditTheField("defra_addrcorcounty");
                        break;
                    case "CONTACT POSTCODE":
                        FormSteps.ThenICanNotEditTheField("defra_addrcorpostcode");
                        break;
                    default:
                        FormSteps.ThenICanNotEditTheField(fieldNames);
                        break;
                }
        }

        public void ThenICanEditTheField(string fieldNames)
        {
            string[] fieldName = fieldNames.Split(':');
            foreach (string field in fieldName)
                switch (field.ToUpper())
                {
                    case "FIRST NAME":
                        FormSteps.ThenICanEditTheField("firstname");
                        break;
                    case "MIDDLE NAME":
                        FormSteps.ThenICanEditTheField("middlename");
                        break;
                    case "LAST NAME":
                        FormSteps.ThenICanEditTheField("lastname");
                        break;
                    case "PRINCIPAL EMAIL ADDRESS":
                        FormSteps.ThenICanEditTheField("emailaddress1");
                        break;
                    case "PRINCIPAL PHONE":
                        FormSteps.ThenICanEditTheField("telephone1");
                        break;
                    case "PREFERRED METHOD OF CONTACT":
                        FormSteps.ThenICanEditTheField("preferredcontactmethodcode");
                        break;
                    case "TITLE/SALUTATION":
                        FormSteps.ThenICanEditTheField("defra_title");
                        break;
                    case "BUILDING NUMBER":
                        FormSteps.ThenICanEditTheField("defra_addrcorbuildingnumber");
                        break;
                    case "BUILDING NAME":
                        FormSteps.ThenICanEditTheField("defra_addrcorbuildingname");
                        break;
                    case "STREET":
                        FormSteps.ThenICanEditTheField("defra_addrcorstreet");
                        break;
                    case "CONTACT TOWN":
                        FormSteps.ThenICanEditTheField("defra_addrcortown");
                        break;
                    case "CONTACT COUNTY":
                        FormSteps.ThenICanEditTheField("defra_addrcorcounty");
                        break;
                    case "CONTACT POSTCODE":
                        FormSteps.ThenICanEditTheField("defra_addrcorpostcode");
                        break;
                    default:
                        break;
                }
        }

        public void ThenICanEditTheFields(string fieldNames)
        {
            string[] fieldName = fieldNames.Split(':');
            foreach (string field in fieldName)
                switch (field.ToUpper())
                {
                    case "FIRST NAME":
                        FormSteps.ThenICanEditTheField("firstname");
                        break;
                    case "MIDDLE NAME":
                        FormSteps.ThenICanEditTheField("middlename");
                        break;
                    case "LAST NAME":
                        FormSteps.ThenICanEditTheField("lastname");
                        break;
                    case "PRINCIPAL EMAIL ADDRESS":
                        FormSteps.ThenICanEditTheField("emailaddress1");
                        break;
                    case "PRINCIPAL PHONE":
                        FormSteps.ThenICanEditTheField("telephone1");
                        break;
                    case "PREFERRED METHOD OF CONTACT":
                        FormSteps.ThenICanEditTheField("preferredcontactmethodcode");
                        break;
                    case "TITLE/SALUTATION":
                        FormSteps.ThenICanEditTheField("defra_title");
                        break;
                    case "BUILDING NUMBER":
                        FormSteps.ThenICanEditTheField("defra_addrcorbuildingnumber");
                        break;
                    case "BUILDING NAME":
                        FormSteps.ThenICanEditTheField("defra_addrcorbuildingname");
                        break;
                    case "STREET":
                        FormSteps.ThenICanEditTheField("defra_addrcorstreet");
                        break;
                    case "CONTACT TOWN":
                        FormSteps.ThenICanEditTheField("defra_addrcortown");
                        break;
                    case "CONTACT COUNTY":
                        FormSteps.ThenICanEditTheField("defra_addrcorcounty");
                        break;
                    case "CONTACT POSTCODE":
                        FormSteps.ThenICanEditTheField("defra_addrcorpostcode");
                        break;
                    default:
                        break;
                }
        }

        [When("I Switch to '([^']*)'")]
        public void WhenISwitchTheGridView(string gridView)
        {
            GridSteps.WhenISwitchToTheViewInTheGrid(gridView);
        }

        [When("I open the first application")]
        public void WhenIOpenTheFirstRecord()
        {
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
        }

        [When(@"I filter with '(.*)' is '(.*)' to '(.*)'")]
        [When(@"I filter with '(.*)' is '(.*)' to '(.*)' in PTS Application")]
        public void WhenISearchWithFilters(string filterName, string Operator, string Value)
        {
            GridSteps.WhenISearchByAdvancedFilterInTheGrid(filterName, Operator, Value);
        }

        [When("I go to the tab '(.*)'")]
        public void WhenIGoToTheTab(string tabName)
        {
            EntitySteps.ISelectTab(tabName);
        }

        [When("I open the '(.*)' application")]
        [When("I open the '{string}' application")]
        public void WhenIOpenTheGivenApplication(string applicationNumber)
        {
            GridSteps.WhenISearchForInTheGrid(applicationNumber);
            GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
        }

        [When("I search the '(.*)' application")]
        public void WhenISearhTheGivenApplication(string applicationNumber)
        {
            GridSteps.WhenISearchForInTheGrid(applicationNumber);
        }

        [Then("I Verify the No data available '(.*)' messsage")]
        public void ThenIVerifyTheNoDataMessage(string message)
        {
            GridSteps.VerifyNoDataAvailableMessage(message);
        }

        [Then("I Verify if '(.*)' coloumn is available in Duplicate subgrid")]
        public void ThenIVerifyIfColoumnIsAvailable(string columnName)
        {
            Trade.Plants.SpecFlowBindings.Steps.GridSteps.CheckColumnExists(columnName, "Duplicates_subgrid");
        }

        [Then("I Verify the '(.*)' coloumns are present")]
        public void ThenIVerifyColoumnsArePresent(string columnNames)
        {
            string[] columnName = columnNames.Split('|');
            foreach (string column in columnName)
            {
                Trade.Plants.SpecFlowBindings.Steps.GridSteps.CheckColumnExists(column, "");
            }
        }

        [Then("I Verify the '(.*)' coloumn is present")]
        public void ThenIVerifyColoumnISPresent(string columnName)
        {
            Trade.Plants.SpecFlowBindings.Steps.GridSteps.CheckColumnExists(columnName, "");
        }

        [Then("I Verify the '(.*)' Failed Verification Check Error Message")]
        public void ThenIVerifyTheFailedVerificationCheckErrorMessage(string Checks)
        {
            EntitySteps.ISelectTab("Verification Checks");
            SharedSteps.WaitForScriptProcessing();
            if (Checks.ToUpper().Equals("MICROCHIP"))
                GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(0);
            else if (Checks.ToUpper().Equals("EVIDENCE"))
                GridSteps.WhenIOpenTheRecordAtPositionInTheGrid(1);
            SharedSteps.WaitForScriptProcessing();
            CommandSteps.ClickCommand("Fail");
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField("Verification Check can't be failed. Couldn't find a reason to fail this check. Please add a fail reason and try again.", "dialogMessageText");
        }

        [Then("I verify the copy of the '([^']*)' Email in Timeline")]
        public void ThenIVerifyTheCopyOfEmail(string timelineCopy)
        {
            CommandSteps.ClickCommand("Refresh");
            SharedSteps.WaitSeconds(30);
            CommandSteps.ClickCommand("Refresh");
            SharedSteps.WaitForScriptProcessing();

            if (timelineCopy.ToUpper().Equals("CONFIRMATION"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Pet travel document application received"));
            }
            else if (timelineCopy.ToUpper().Equals("APPROVED"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Pet travel document approved"));
               // Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("approved"));
            }
            else if (timelineCopy.ToUpper().Equals("REJECTION"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Pet travel document application unsuccessful"));
                Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("unsuccessful"));
            }
            else if (timelineCopy.ToUpper().Equals("REJECTION DUE TO SUSPENDED PET OWNER"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Pet travel document application unsuccessful"));
                Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("You are currently suspended from the Northern Ireland Pet Travel Scheme. You cannot apply for a Pet Travel Document until your suspension period has ended."));
            }
            else if (timelineCopy.ToUpper().Equals("REVOCATION"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Pet travel document cancelled"));
                Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("cancelled"));
            }
            else if (timelineCopy.ToUpper().Equals("SUSPENSION"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Suspension notice: Non-attendance at SPS inspection facilities in Northern Ireland"));
                Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("you are suspended from the Northern Ireland Pet Travel Scheme"));
            }
            else if (timelineCopy.ToUpper().Equals("SUSPENSION WRITTEN WARNING"))
            {
                Assert.IsTrue(TimelineSteps.GetTimelineRecordTitle("Suspension written warning: Non-attendance at SPS inspection facilities in Northern Ireland"));
                Assert.IsTrue(TimelineSteps.GetTimelineRecordBody("we are issuing you with a written warning"));
            }

        }

        [Then("I verify the revocation error message")]
        public void ThenIVerifyTheRevocationErrorMessage()
        {
            CommandSteps.ClickCommand("Revoke");
            SharedSteps.WaitForScriptProcessing();
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField("You are about to revoke the application record. Do you want to continue with this action? This action cannot be undone.", "dialogMessageText");
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField("Application can't be revoked. Couldn't find a reason to revoke this PTD application. Please add a reason for revocation and try again.", "dialogMessageText");
            SharedSteps.WaitForScriptProcessing();
        }

        [Then("I Verify the Rejection messages")]
        public void ThenIVerifyTheRejectionMessages()
        {
            CommandSteps.ClickCommand("Reject");
            SharedSteps.WaitForScriptProcessing();
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField("You are about to reject the application record. Do you want to continue with this action?", "dialogMessageText");
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();

            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField("Application can't be rejected. Couldn't find a reason to reject this PTD application. Please add a reason for rejection and try again.", "dialogMessageText");
        }

        [Then("I verify revoke date and reason is not populated")]
        public void ThenIVerifyRevokeDateAndReasonIsNotPopulated()
        {
            EntitySteps.ThenICanNotSeeTheField("nipts_reasonforrevocation");
            EntitySteps.ThenICanNotSeeTheField("nipts_daterevoked");
        }

        [Then("I cannot edit '(.*)' Details")]
        public void ThenICannotEditDetails(string field)
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            if (field.ToUpper().Equals("PET"))
            {
                ThenICannotEditTheField("Pet Name:Species:Breed:AnimalSex:Date of Birth:Approx Age:Colourid:Unique Features:Microchip Number:Microchipped Date");

            }
            else if (field.ToUpper().Equals("PET OWNER"))
            {
                ThenICannotEditTheField("Owner Type:Name:Email:Charity Name:Address Line 1:Address Line 2:Town:Postcode:County:Phone");

            }
            else if (field.ToUpper().Equals("APPLICANT DETAILS"))
            {
                ThenICannotEditTheField("Applicant Name:Applicant Email:Applicant address line 1:Applicant address line 2:Applicant Town:Applicant Postcode:Applicant County:Applicant Phone");
            }
            else if (field.ToUpper().Equals("PET OWNER CONTACT"))
            {
                ThenICannotEditTheField("First Name:Middle Name:Last Name:Principal Email Address:Principal Phone:Preferred Method of Contact:Title/Salutation:Building Number:Building Name:Street:CONTACT Town:CONTACT County:CONTACT PostCode");
            }
        }


        [Then("I can edit '(.*)' Details")]
        public void ThenICanEditDetails(string field)
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            if (field.ToUpper().Equals("PET OWNER CONTACT"))
            {
                ThenICanEditTheFields("First Name:Middle Name:Last Name:Principal Email Address:Principal Phone:Preferred Method of Contact:Title/Salutation:Building Number:Building Name:Street:CONTACT Town:CONTACT County:CONTACT PostCode:CONTACT Country");
            }
        }

        [Then("I cannot edit '(.*)' Details for Pending Application")]
        public void ThenICannotEditDetailsForPendingApplication(string field)
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            if (field.ToUpper().Equals("PET"))
            {
                ThenICannotEditTheField("Pet Name:Species:Breed:Sex:Date of Birth:Approx Age:Colour:Unique Features:Microchip Number:Microchipped Date");

            }
            else if (field.ToUpper().Equals("REVOKE PENDING PET"))
            {
                ThenICannotEditTheField("Pet Name:Breed:Sex:Date of Birth:Approx Age:Colour:Unique Features:Microchip Number:Microchipped Date");

            }
            else if (field.ToUpper().Equals("PET OWNER"))
            {
                ThenICannotEditTheField("Owner Type:Name:Email:Charity Name:Address Line 1:Address Line 2:Address Line 3:Town:Postcode:County:Phone");

            }
            else if (field.ToUpper().Equals("APPLICANT DETAILS"))
            {
                ThenICannotEditTheField("Applicant Name:Applicant Email:Applicant address line 1:Applicant address line 2:Applicant address line 3:Applicant Town:Applicant Postcode:Applicant County:Applicant Phone");
            }
        }

        [When("I sort the coloumn '(.*)' by '(.*)'")]
        public void WhenISortTheColumn(string ColumnName, string SortBy)
        {
            if (ColumnName.ToUpper().Equals("SUBMISSION DATE"))
                GridSteps.WhenISortByInTheGrid("nipts_submissiondate", SortBy);
        }

        [When(@"I click Open Record from the timeline")]
        public static void WhenIClickOpenRecordFromTheTimeline()
        {
            TimelineSteps.WhenIClickOpenRecordFromTheTimeline();
        }

        [Then(@"the subject of email should reads '(.*)'")]
        public void ThenTheSubjectOfEmailShouldReads(string emailSubject)
        {
            var latestEmailSubject = TimelineSteps.ThenTheSubjectOfEmailShouldReads(emailSubject);
            latestEmailSubject.Should().Be(emailSubject);
        }

        [When(@"I marked the case as Pending")]
        public void WhenIMarkedTheCaseAsPending()
        {
            CommandSteps.ClickCommand("Pending");
            _driver.WaitForPageToLoad();
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
        }

        [When(@"I switched to PETS Application")]
        public void WhenISwitchedToPetsApplication()
        {
            var windowHandle = _scenarioContext.Get<string>("WindowHandle");
            _driver.SwitchTo().Window(windowHandle);
        }

        [Then("the value of '(.*)' is '(.*)' in the PTD application")]
        public void ThenTheValueOfIsInThePTDApplication(string field, string value)
        {
            if (field.ToUpper().Equals("MICROCHIP NUMBER"))
                ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_microchipnum", "text", "field", "");
            else if (field.ToUpper().Equals("NAME"))
                ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_ownername", "text", "field", "");
        }

        [When(@"I Click on New to create an offline application")]
        public void WhenICreateAnOfflineApplication()
        {
            CommandSteps.ClickCommand("New");
            _driver.WaitForPageToLoad();
            SharedSteps.WaitForScriptProcessing();
        }

        [When(@"I enter '(.*)' as '(.*)'")]
        public void WhenIEnterOfflineApplicatinNameAs(string field, string value)
        {
            switch (field.ToUpper())
            {
                case "APPLICANT NAME":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_applicantid", "lookup", "field", 1);
                    //ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_applicantid", "lookup", "field", "");
                    break;
                case "EMAIL":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlineemail", "text", "field", 1);
                    break;
                case "APPLICATION TYPE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_applicationlanguage", "buttonset", "field", 1);
                    break;
                case "ADDRESS LINE 1":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlineaddressline1", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlineaddressline1", "text", "field", "");
                    break;
                case "ADDRESS LINE 2":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlineaddressline2", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlineaddressline2", "text", "field", "");
                    break;
                case "ADDRESS LINE 3":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlineaddressline3", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlineaddressline3", "text", "field", "");
                    break;
                case "TOWN":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlinetown", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlinetown", "text", "field", "");
                    break;
                case "POSTCODE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlinepostcode", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlinepostcode", "text", "field", "");
                    break;
                case "COUNTY":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlinecounty", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlinecounty", "text", "field", "");
                    break;
                case "COUNTRY":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlinecountry", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_offlinecountry", "text", "field", "");
                    break;
                case "PHONE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_offlinephone", "text", "field", 1);
                    break;
                case "OWNER TYPE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_ownertype", "buttonset", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_ownertype", "buttonset", "field", "");
                    break;
                case "PET NAME":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petname", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petname", "text", "field", "");
                    break;
                case "SPECIES":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_pettype", "buttonset", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_pettype", "buttonset", "field", "");
                    break;
                case "BREED":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petbreedid", "lookup", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petbreedid", "lookup", "field", "");
                    break;
                case "ADDITIONAL BREED":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petbreeddetails", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petbreeddetails", "text", "field", "");
                    break;
                case "SEX":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_animalsex", "buttonset", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_animalsex", "buttonset", "field", "");
                    break;
                case "AGE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petapproxage", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petapproxage", "text", "field", "");
                    break;
                case "COLOUR":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petcolourid", "lookup", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petcolourid", "lookup", "field", "");
                    break;
                case "OTHER COLOUR":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petothercolour", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petothercolour", "text", "field", "");
                    break;
                case "UNIQUE FEATURE":
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petuniquefeatures", "text", "field", 1);
                    ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_petuniquefeatures", "text", "field", "");
                    break;
                case "MICROCHIP NUMBER":
                    if (value.ToUpper().Equals("AUTO"))
                    {
                        var microchiNumber = Utils.GenerateMicrochipNumber();
                        _scenarioContext.Add("MicrochipNumber", microchiNumber);
                        EntitySteps.WhenIEnterInTheField(microchiNumber, "nipts_microchipnum", "text", "field", 1);
                        ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(microchiNumber, "nipts_microchipnum", "text", "field", "");
                    }
                    else
                    {
                        EntitySteps.WhenIEnterInTheField(value, "nipts_microchipnum", "text", "field", 1);
                        ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_microchipnum", "text", "field", "");
                    }
                    break;
                case "MICROCHIPPED DATE":
                    if (value.StartsWith("CurrentDate+"))
                    {
                        value = Utils.GetFutureDate(int.Parse(value.Substring(12)));
                    }
                    else if(value.Equals("Today"))
                    {
                        value = Utils.GetCurrentDate("dd/MM/yyyy");
                    }
                    EntitySteps.WhenIEnterInTheField(value, "nipts_microchippeddate", "text", "field", 1);
                    break;
                case "DATE OF BIRTH":
                    if (value.StartsWith("CurrentDate+"))
                    {
                        value = Utils.GetFutureDate(int.Parse(value.Substring(12)));
                    }
                    else if (value.Equals("Today"))
                    {
                        value = Utils.GetCurrentDate("dd/MM/yyyy");
                    }
                    EntitySteps.WhenIEnterInTheField(value, "nipts_petdob", "text", "field", 1);
                    break;
            }
        }

        [When(@"I Click on Save")]
        public void WhenIClickOnSave()
        {
            Thread.Sleep(1000);
            CommandSteps.ClickCommand("Save");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            SharedSteps.WaitForScriptProcessing();
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            SharedSteps.WaitForScriptProcessing();
            Thread.Sleep(5000);
        }

        [Then(@"I see the Application Reference number generated")]
        public void ThenISeeTheApplicationReferenceNumber()
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            string PTD_Reference = EntitySteps.ThenIGetTheHeaderTitle();
            Utils.AppendToLoginLog(("ApplicationReferenceNumber", PTD_Reference));
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(PTD_Reference, "nipts_applicationreference", "text", "field", "");
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(PTD_Reference, "nipts_documentreference", "text", "field", "");

        }

        [Then(@"I can see the submission date and time")]
        public void ThenICanSeeTheSubmissionDateTime()
        {
            ModalFormSteps.ThenICanSeeAValueTheModalForm("nipts_submissiondate", "text", "field", "");
        }

        [Then(@"I dont see the Email in timeline")]
        public void ThenIDontSeeTheEmailInTimeline()
        {
            Assert.IsTrue(TimelineSteps.TimelineRecordNotPresent());
        }

        [Then(@"I cannot see '(.*)' command")]
        public void ThenICanorCannotSeeCommand(string command)
        {
            ModalFormSteps modalFormSteps = new ModalFormSteps(_scenarioContext);
            modalFormSteps.ThenICanSeeTheCommandWithinTheModalForm("cannot", command, "");
        }

        [Then(@"I See the '(.*)' notification")]
        [Then(@"I See the error '(.*)' notification")]
        public void ThenISeeTheErrorNotification(string errorMessage)
        {
            EntitySteps.ThenICanSeeAnInfoFormNotificationStating(errorMessage);
        }

        [Then(@"I See an error '(.*)' when Authorising the application")]
        public void ThenISeeAnError(string errorMessage)
        {
            CommandSteps.ClickCommand("Authorise");
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField(errorMessage, "dialogMessageText");
            SharedSteps.WaitForScriptProcessing();
        }

        [Then(@"I move the application to Revoke Pending status")]
        public void ThenIMoveTeApplicationToRevokePending()
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Revoke");
            SharedSteps.WaitForScriptProcessing();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            ThenTheStatusIsChangedTo("Revoke Pending");
        }

        [When(@"I create a new applicant in IDCOMS")]
        public void WhenICreateNewApplicant()
        {
            SharedSteps.WaitForScriptProcessing();
            LookupSteps.WhenIClickTheNewButtonInTheLookup("nipts_applicantid");
            SharedSteps.WaitForScriptProcessing();
            var firstName = "Auto" + Utils.GenerateRandomNumber();
            var phoneNumber = Utils.GenerateRandomUKPhonenumber();
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate(firstName, "firstname", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("user", "lastname", "text");
            //QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("Automation_offlineuser@email.com", "emailaddress1", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("117", "defra_addrcorbuildingnumber", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("Oxford street", "defra_addrcorstreet", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("London", "defra_addrcortown", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("Greater London", "defra_addrcorcounty", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate("BA1 1ER", "defra_addrcorpostcode", "text");
            QuickCreateSteps.WhenIEnterInTheFieldOnTheQuickCreate(phoneNumber, "telephone1", "text");
            SharedSteps.WaitForScriptProcessing();
            QuickCreateSteps.WhenISaveTheQuickCreate();
            SharedSteps.WaitForScriptProcessing();
        }

        [When(@"I create a New Suspect Non Compliance")]
        public void WhenICreateSNC()
        {
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            EntitySteps.ISelectTab("SNCs");
            SharedSteps.WaitForScriptProcessing();
            CommandSteps.WhenISelectTheCommand("Add New Suspect Non Compliance", "nipts_suspectnoncompliance");
            EntitySteps.WhenIEnterInTheField("Berkenhead", "nipts_portoforigin", "text", "field", 1);
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm("Berkenhead", "nipts_portoforigin", "text", "field", "");
            EntitySteps.WhenIEnterInTheField("Belfast", "nipts_destination", "text", "field", 1);
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm("Belfast", "nipts_destination", "text", "field", "");
            var CrossingDate = Utils.GetPastDate(20);
            EntitySteps.WhenIEnterInTheField(CrossingDate, "nipts_crossingdate", "text", "field", 1);
            CommandSteps.ClickCommand("Save");
            _driver.WaitForPageToLoad();
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
            ModalFormSteps.ThenICanSeeAValueTheModalForm("nipts_name", "text", "field", "");
            string SNC = EntitySteps.ThenIGetTheHeaderTitle();
            Utils.AppendToLoginLog(("SNC ", SNC));
        }

        [When(@"I switch to '(.*)' tab")]
        public void WhenISwitchToTab(string tabName)
        {
            EntitySteps.ISelectTab(tabName);
            SharedSteps.WaitForScriptProcessing();
        }

        [When(@"I Log decision in SNC as '(.*)'")]
        public void WhenILogDecisionInSNC(string value)
        {
            EntitySteps.WhenIEnterInTheField(value, "nipts_decision", "buttonset", "field", 4);
            //EntitySteps.WhenIEnterInTheField("Pet does not match the PTD", "nipts_sncreason", "buttonset", "field", 4);
            EntitySteps.WhenIEnterInTheField("Pet does not match the PTD", "nipts_suspectednoncompliancereason", "text", "field");
            CommandSteps.ClickCommand("Log Decision");
            _driver.WaitForPageToLoad();
            PopupSteps.WhenIClickTheButtonOnThePopupDialog("Confirm");
            SharedSteps.WaitForScriptProcessing();
            CommandSteps.ClickCommand("Refresh");
            _driver.WaitForPageToLoad();
        }

        [Then(@"The '(.*)' is set to Current date")]
        public void ThenDecisionDateIsSetToCurrentDate(string fieldName)
        {
            if (fieldName.ToUpper().Equals("DECISION DATE"))
            {
                ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(Utils.GetCurrentDate("dd/MM/yyyy"), "nipts_decisiondate", "inputdatetime", "field", "");
            }
            else if (fieldName.ToUpper().Equals("CLOSE DATE"))
            {
                ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(Utils.GetCurrentDate("dd/MM/yyyy"), "nipts_closedate", "inputdatetime", "field", "");
            }
        }

        [Then(@"I see '(.*)' in Intent to Suspend Letter field")]
        public void ThenISeeIntentToSuspendLetter(string value)
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, "nipts_intenttosuspendletter", "optionset", "field", "");
        }

        [Then(@"I Verify the Grid filter with '(.*)' '(.*)' '(.*)'")]
        public void ThenIVerifyTheGridFilter(string fieldName, string Operator, string value)
        {
            GridSteps.WhenIVerifyAdvancedFilterInTheGrid(fieldName, Operator, value);
        }

        [Then(@"I verify the column '(.*)' is sorted by '(.*)'")]
        public void ThenIVerifyTheColumnIsSorted(string columnName, string sortOption)
        {
            GridSteps.VerifyTheColumnIsSorted(columnName, sortOption);
        }

        [When(@"I open '(.*)' under '(.*)'")]
        public void ThenIOpen(string subArea, string Area)
        {
            Capgemini.PowerApps.SpecFlowBindings.Steps.NavigationSteps.WhenIOpenTheSubAreaUnderTheArea(subArea, Area);
        }

        [Then(@"I '(.*)' see the '(.*)' button in the form")]
        public void ThenICanSeeButtonInForm(string canOCannot, string commandName)
        {
            Defra.Trade.Plants.SpecFlowBindings.Steps.GridSteps.WhenICanSeeCommandInTheSubgrid(canOCannot, commandName, "SNCs_subgrid");
        }

        [When(@"I click on '(.*)' Command")]
        public void ThenIClickCommand(string commandName)
        {
            CommandSteps.ClickCommand(commandName);
            _driver.WaitForPageToLoad();
        }

        [Then(@"I verify the dialog message '(.*)'")]
        public void ThenIVerifyDialog(string dialogMessage)
        {
            Trade.Plants.SpecFlowBindings.Steps.DialogSteps.ThenADialogIsDisplayedWithMessageInTheDialogField(dialogMessage, "dialogMessageText");
        }

        [When(@"I click on '(.*)' button in Dialog")]
        public void WhenIClickOnDialog(string DialogButton)
        {
            PopupSteps.WhenIClickTheButtonOnThePopupDialog(DialogButton);
            SharedSteps.WaitForScriptProcessing();
        }

        [Then(@"I See the '(.*)' value in '(.*)' field")]
        public void ThenISeeTheValueInTheField(string value, string fieldName)
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(value, fieldName, "input", "field", "");
        }

        [Then(@"I Verify the notes added in the Timeline with Title '(.*)' and body '(.*)'")]
        public void ThenIVerifyTheNotesAddedInTimeline(string title, string body)
        {
            Assert.IsTrue(TimelineSteps.ThenIVerifyTheNotesAdded(title, body));
        }

        [Then(@"I verify the field '(.*)' value is '(.*)'")]
        public void ThenIVerifyTheFieldValue(string fieldName, string value)
        {
            switch (fieldName.ToUpper())
            {
                case "APPLICATION REFERENCE":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_applicationreference").Equals(value));
                    break;
                case "PTD REFERENCE":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_documentreference").Equals(value));
                    break;
                case "MICROCHIP NUMBER":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_microchipnum").Equals(value));
                    break;
                case "PET NAME":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_petname").Equals(value));
                    break;
                case "PET OWNER NAME":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_ownername").Equals(value));
                    break;
                case "PET OWNER POSTCODE":
                    Assert.IsTrue(FormSteps.GetValueOfField("nipts_ownerpostcode").Equals(value));
                    break;
                default:
                    break;
            }
        }

        [Then(@"Verify the Rejected date is populated as current date")]
        public void ThenVerifyRejectedDate()
        {
            ModalFormSteps.ThenICanSeeAValueOfInTheFieldWithinTheModalForm(Utils.GetCurrentTime().ToString("dd/MM/yyyy"), "nipts_daterejected", "inputdatetime", "field", "");
        }

        [Then(@"I Verify the button '(.*)' is present in Dialog box")]
        public void ThenIVerifyDialogButton(string dialogButton)
        {
            PopupSteps.WhenIVerifyButtonInThePopupDialog(dialogButton);
        }

        [Then(@"I verify the Appeal decision '(.*)' option")]
        public void ThenIVerifyAppealDecisionOption(string value)
        {
            string[] appealDecision = value.Split(':');
            foreach (string appeadDecisionValue in appealDecision)
            {
                EntitySteps.WhenIEnterInTheField(appeadDecisionValue, "nipts_appealdecision", "buttonset", "field", 1);
            }
        }

        [When(@"I open the previously saved application")]
        public void WhenIOpenPrevouslySavedApplication()
        {
            WhenIOpenTheGivenApplication(_scenarioContext.Get<string>("PTDReferenceNumber"));
            Assert.IsTrue(EntitySteps.ThenIGetTheHeaderTitle().Equals(_scenarioContext.Get<string>("PTDReferenceNumber")));
        }

        [Then(@"I verify the error message for the offline contact")]
        public void ThenIVerifyErrorMessageForOfflineContact()
        {
            SharedSteps.WaitForScriptProcessing();
            LookupSteps.WhenIClickTheNewButtonInTheLookup("nipts_applicantid");
            SharedSteps.WaitForScriptProcessing();
            QuickCreateSteps.WhenISaveTheQuickCreate();
            SharedSteps.WaitForScriptProcessing();
        }

        [Then(@"I Verify '(.*)' is not available and '(.*)' is available in Appeal decision")]
        public void ThenIVerifyAppealOptionIsNotAvailableAndAvailable(string options, string optionValues)
        {
            EntitySteps.WhenIVerifyTheValueIsNotPresentInDropDown("nipts_appealdecision", options, optionValues);
        }

        [Then(@"I verify the parital field '(.*)' value is '(.*)'")]
        public void ThenIVerifyThePartialFieldValue(string fieldName, string value)
        {
            switch (fieldName.ToUpper())
            {
                case "APPLICATION REFERENCE":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_applicationreference")).Contains(value));
                    break;
                case "PTD REFERENCE":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_documentreference")).Contains(value));
                    break;
                case "MICROCHIP NUMBER":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_microchipnum")).Contains(value));
                    break;
                case "PET NAME":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_petname")).Contains(value));
                    break;
                case "PET OWNER NAME":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_ownername")).Contains(value));
                    break;
                case "PET OWNER POSTCODE":
                    Assert.IsTrue(Convert.ToString(FormSteps.GetValueOfField("nipts_ownerpostcode")).Contains(value));
                    break;
                default:
                    break;
            }
        }

        [Then(@"I Verify Close Letter field is updated as '(.*)'")]
        public void ThenIVerifyCloseLetterFieldIsUpdatedAs(string IntentToSuspend)
        {
            EntitySteps.ThenICanSeeAValueOfInTheField(IntentToSuspend, "nipts_closeletter", "text");
        }

        [When(@"I Log decision in SNC creation as '(.*)'")]
        public void WhenILogDecisionInSNCCreation(string value)
        {
            EntitySteps.WhenIEnterInTheField(value, "nipts_decision", "buttonset", "field", 4);
        }

        [When("I click on Log Decision button without selecting the SNC Reason")]
        public void WhenIClickOnLogDecisionButtonWithoutSelectingTheSNCReason()
        {
            CommandSteps.ClickCommand("Log Decision");
            _driver.WaitForPageToLoad();
        }

    }
}
