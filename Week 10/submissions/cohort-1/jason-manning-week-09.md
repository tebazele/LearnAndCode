# **Week 9: SOLID Principles**

This README showcases examples of applying each of the SOLID principles to a sample codebase with a focus on improving code maintainability, extensibility, and testability. The purpose of this example is to demonstrate the positive impact of following the SOLID principles on software quality and technical excellence.

## **Table of Contents**

- **[Single Responsibility Principle](#single-responsibility-principle)**
- **[Open Closed Principle](#open-closed-principle)**
- **[Liskov Substitution Principle](#liskov-substitution-principle)**
- **[Interface Segregation Principle](#interface-segregation-principle)**
- **[Dependency Inversion Principle](#dependency-inversion-principle)**
- **[SOLID Principles Explanation of Examples](#solid-principles-explanation-of-examples)**

## **Single Responsibility Principle**

**Before:**

```cs
namespace IRIS.Fiscal.Plugins
{
    using CCLLC.CDS.Sdk;
    using Microsoft.Xrm.Sdk.Query;
    using Shared.Proxies;
    using System;
    using System.Collections.Generic;

    public class BulkGenerationIC211ReportsApi : PluginBase
    {
        public BulkGenerationIC211ReportsApi(string unsecureConfig, string secureConfig) : base(unsecureConfig, secureConfig)
        {
            RegisterApiHandler<IrisBulkGenerationIC211ReportsApiRequest, IrisBulkGenerationIC211ReportsApiResponse>(OnExecute);
        }

        private static void OnExecute(ICDSPluginExecutionContext executionContext, IrisBulkGenerationIC211ReportsApiRequest request, IrisBulkGenerationIC211ReportsApiResponse response)
        {
            var target = request.Target;
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            var processName = $"{nameof(BulkGenerationIC211ReportsApi)}.{nameof(OnExecute)}";
            executionContext.Trace($"Entered {processName}");

            _ = request ?? throw new ArgumentNullException(nameof(request));
            _ = response ?? throw new ArgumentNullException(nameof(response));

            IList<Account> sureties = GetSuretiesWithIC211ReportingRequirements(executionContext);

            foreach (Account surety in sureties)
            {
                IrisIC211Report irisIC211Report = new IrisIC211Report
                {
                    IrisReportingPeriodId = request.Target,
                    IrisSuretyCompanyId = surety
                };

                executionContext.OrganizationService.Create(irisIC211Report);
            }

            executionContext.Trace($"Exiting {processName} - Completed.");
        }

        private static IList<Account> GetSuretiesWithIC211ReportingRequirements(ICDSPluginExecutionContext executionContext)
        {
            IList<Account> suretyRecords = executionContext.OrganizationService.Query<Account>()
                .Select(field => new { field.Id, field.IrisAccountClass, field.IrisSuretyReportingRequirementCode })
                .WhereAll(accountid => accountid
                    .Attribute(Account.Fields.IrisAccountClass).Is<int>(ConditionOperator.ContainValues, (int)GlobalEnums.eIrisAccountclasstypes.Carrier)
                    .Attribute(Account.Fields.IrisSuretyReportingRequirementCode).Is<int>(ConditionOperator.ContainValues, (int)Account.eIrisSuretyReportingRequirementCode.IC211))
                .RetrieveAll();

            return suretyRecords;
        }


    }
}
```

## **Open Closed Principle**

**Before:**

```cs
namespace IRIS.EDPFramework.Plugins.Validation.Tests
{
    using System.Linq;
    using CCLLC.CDS.Sdk;
    using Microsoft.Xrm.Sdk;
    using Shared.Proxies;

    public abstract class FieldTestBase : IFieldValidationTest
    {
        private string ErrorNumber { get; }

        private string DefaultErrorText { get; }

        private int TargetErrorCode { get; }

        private string[] TargetDNFields { get; }

        public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, string defaultErrorText, params string[] targetDNFields)
        {
            TargetErrorCode = (int)targetCode;
            ErrorNumber = errorNumber;
            DefaultErrorText = defaultErrorText;
            TargetDNFields = targetDNFields;
        }

        public FieldTestBase(GlobalEnums.eIrisNccifielderrorcodes targetCode, string errorNumber, params string[] targetDNFields)
            : this(targetCode, errorNumber, null, targetDNFields)
        {
        }

        public bool IsApplicableTest(OptionSetValue errorCode, string fieldDN)
        {
            return errorCode?.Value == TargetErrorCode
                && (TargetDNFields.Length == 0
                    || TargetDNFields.Contains(fieldDN));
        }

        public bool IsSpecificForDNField(string fieldDN)
        {
            return TargetDNFields?.Contains(fieldDN) == true;
        }

        public abstract ValidationError Test(ICDSExecutionContext executionContext, IrisIAIABCTransaction transaction, string fieldName);

        protected ValidationError CreateAcknowledgementErrorRecord(ICDSExecutionContext executionContext, string fieldName, IrisDNFieldValue dnFieldValue)
        {
            var errorText = dnFieldValue?.IrisErrorText
                ?? DefaultErrorText
                ?? "Invalid value.";

            return CreateAcknowledgementErrorRecord(executionContext, fieldName, errorText);
        }

        protected ValidationError CreateAcknowledgementErrorRecord(ICDSExecutionContext executionContext, string fieldName, string errorText = null)
        {
            string dnnumberOfTheField = fieldName?.Substring(2, 4);
            errorText = errorText
                ?? DefaultErrorText
                ?? "Invalid value";

            executionContext.Trace(CCLLC.Core.eSeverityLevel.Warning, $"Validation Error: DN={dnnumberOfTheField}, Error={ErrorNumber}-{errorText}");

            ValidationError errorRecord = new ValidationError
            {
                ElementNumber = dnnumberOfTheField,
                ErrorNumber = ErrorNumber,
                ErrorText = errorText
            };
            return errorRecord;
        }
    }
}

```

## **Liskov Substitution Principle**

**Before:**

```cs
namespace IRIS.EDPFramework.Plugins.Validation.FieldTests
{
    using System.Collections.Generic;
    using System.Linq;
    using CCLLC.CDS.Sdk;
    using IRIS.EDPFramework.Plugins.Helpers;
    using IRIS.EDPFramework.Plugins.Validation.Tests;
    using Shared.Proxies;

    public class InvalidCodeTest : FieldTestBase
    {
        public InvalidCodeTest()
            : base(GlobalEnums.eIrisNccifielderrorcodes._058InvalidCode, "058")
        {
        }

        public override ValidationError Test(ICDSExecutionContext executionContext, IrisIAIABCTransaction transaction, string fieldName)
        {
            string processName = $"{nameof(FieldTests)}.{nameof(InvalidCodeTest)}";
            executionContext.Trace($"Entered {processName} for field {fieldName}");

            string fieldValue = transaction.GetPropertyValue<string>(fieldName);
            if (!string.IsNullOrEmpty(fieldValue))
            {
                string dnnumberOfTheField = fieldName.Substring(2, 4);
                IrisDNFieldValue dnFieldValues = InstructionsHelper.FetchDNFieldValueRecord(executionContext, dnnumberOfTheField);

                if (!IsAcceptableValue(dnFieldValues, fieldValue))
                {
                    ValidationError errorRecord = CreateAcknowledgementErrorRecord(executionContext, fieldName, dnFieldValues);
                    return errorRecord;
                }
            }

            executionContext.Trace($"Exiting {processName} - Completed.");
            return null;
        }

        private static bool IsAcceptableValue(IrisDNFieldValue dnFieldValues, string fieldValue)
        {
            if (dnFieldValues?.IrisValues is null)
            {
                return true;
            }

            // If the value is a regex pattern test the pattern now.
            if (dnFieldValues.IrisValues.StartsWith("REGEX:"))
            {
                var pattern = dnFieldValues.IrisValues.Substring(6);
                var regExPattern = new System.Text.RegularExpressions.Regex(pattern);

                return regExPattern.Match(fieldValue).Success;
            }

            // Assume the value is a delimited list and check for a match on any value
            HashSet<string> possibleValues = new HashSet<string>(dnFieldValues.IrisValues
                .Replace(" ", string.Empty)
                .Split(','));

            return possibleValues.Contains(fieldValue);

        }
    }
}

```



## **Interface Segregation Principle**



## **Dependency Inversion Principle**

## **SOLID Principles: Explanation of Examples**

Below is an explanation of each example in the context of the corresponding SOLID principle.

### **Single Responsibility Principle (SRP)**

- **Before**: **`BulkGenerationIC211ReportsApi`** class serves one purpose. It creates new IC211 Reports based on the parent Surety's reporting requirements and company class.

### **Open/Closed Principle (OCP)**

- **Before**: The **`FieldTestBase`** is implementing the interface **`IFieldValidationTest`** in order to extend the functionality of the class without modifying the behavior of the **`FieldTestBase`**. Open to extension but closed for modification. 

### **Liskov Substitution Principle (LSP)**

- **Before**: The **`InvalidCodeTest`** inherits from **`FieldTestBase`** and extends functionality from the parent class. I can't tell if it is following the principle or not and if it is not allowing functionality that the parent class is able to do. 

### **Interface Segregation Principle (ISP)**

- **Before**: I couldn't find an example of this in the codebase but I do know we have an example of this with our user roles and permissions that follows the idea here. So we have user roles like 'IBR Editor', 'Coverage Editor', or 'admin' that follow the interface segregation principle. Rather than everyone being an admin and we then try to limit specific people because they should not do certain things. Instead we have small and clearly defined user roles that we can apply to a user. If an someone needs to be able to edit IBR's but not coverages we simply give them 'IBR editor' role instead of giving them admin role and trying to account for 'Coverage Editor' capabilities. 

### **Dependency Inversion Principle (DIP)**

- **Before**: Honestly, I struggled to find or recognize an example of the dependency inversion principle in our codebase. I know that classes should rely on interfaces or abstract classes which some of my examples above do, but I am not sure how to isolate out that specific principle being applied. 
