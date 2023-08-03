# **Week 3: Functions - Refactoring Example**

This README showcases an example of refactoring code with a focus on improving function names and structure. The purpose of this example is to demonstrate the positive impact of well-named and well-structured functions on code readability and maintainability.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```cs
        private static void BeforeCreateSetExcessInsuranceName(ICDSPluginExecutionContext executionContext, IrisExcessInsurancePolicy target, EntityReference createdId)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            var processName = $"{nameof(SetRecordNamePlugin)}.{nameof(BeforeCreateSetExcessInsuranceName)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            DateTime? excessInsurancePolicyEffectiveDate = target.IrisPolicyEffectiveDate;
            string excessInsurancePolicyNumber = target.IrisPolicyNumber;
            EntityReference surety = target.IrisInsuredSuretyCompanyId;
            string excessInsuranceSuretyName = GetSuretyName(executionContext, surety); // Method written within the class / even if private should still have access

            excessInsuranceSuretyName = excessInsuranceSuretyName.Trim();
            excessInsurancePolicyNumber = excessInsurancePolicyNumber.Trim();
            string generatedExcessInsuranceRecordName = excessInsuranceSuretyName;
            string excessInsuranceEffectiveDateReformat = excessInsurancePolicyEffectiveDate?.ToShortDateString();

            generatedExcessInsuranceRecordName += $" | {excessInsuranceEffectiveDateReformat ?? ""} | {excessInsurancePolicyNumber ?? ""}";

            target.IrisName = generatedExcessInsuranceRecordName;

            executionContext.Trace($"Exiting {processName} - Completed");
        }

```

## **After Refactoring**

```cs
        private static void BeforeCreateSetExcessInsuranceName(ICDSPluginExecutionContext executionContext, IrisExcessInsurancePolicy target, EntityReference createdId)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            var processName = $"{nameof(SetRecordNamePlugin)}.{nameof(BeforeCreateSetExcessInsuranceName)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            DateTime? excessInsurancePolicyEffectiveDate = target.IrisPolicyEffectiveDate;
            string excessInsurancePolicyNumber = target.IrisPolicyNumber;
            EntityReference surety = target.IrisInsuredSuretyCompanyId;
            string excessInsuranceSuretyName = GetSuretyName(executionContext, surety); 

            string generatedExcessInsuranceRecordName = GenerateExcessInsuranceRecordName(excessInsuranceSuretyName, excessInsurancePolicyNumber, excessInsurancePolicyEffectiveDate);

            target.IrisName = generatedExcessInsuranceRecordName;

            executionContext.Trace($"Exiting {processName} - Completed");
        }

        private static string GenerateExcessInsuranceRecordName(string excessInsuranceSuretyName, string excessInsurancePolicyNumber, DateTime? excessInsurancePolicyEffectiveDate)
        {
            excessInsuranceSuretyName = excessInsuranceSuretyName.Trim();
            excessInsurancePolicyNumber = excessInsurancePolicyNumber.Trim();
            string generatedExcessInsuranceRecordName = excessInsuranceSuretyName;
            string excessInsuranceEffectiveDateReformat = excessInsurancePolicyEffectiveDate?.ToShortDateString();

            generatedExcessInsuranceRecordName += $" | {excessInsuranceEffectiveDateReformat ?? ""} | {excessInsurancePolicyNumber ?? ""}";

            return generatedExcessInsuranceRecordName;
        }

```

## **Refactoring Explanation**

In this refactoring example, we made the following changes to improve the function names and structure:

1. Initially when I was working on the function, I just wanted to get it to work, so I had it handle the trimming of white spaces around names and formatting of the dates.
2. Created a separate function that handled all of this behavior.
3. Felt like I had strong naming conventions (although a little bit longer), the names are clear, concise and let the user know what the variable is referring to
   
These changes make the code more readable and maintainable by providing clearer context and reducing ambiguity in the function's purpose and structure.
