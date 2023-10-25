# **Week 12: Emergent Design**

This README showcases examples related to the concept of emergent design, focusing on applying principles learned from Clean Code and other resources that can result in improvements to your codebase through continuous, iterative enhancements.

## **Table of Contents**

- **[Example 1: Refactoring and Simplifying Code](#example-1-refactoring-and-simplifying-code)**
- **[Example 2: Enhancing Code Maintainability through Iterations](#example-2-enhancing-code-maintainability-through-iterations)**

## **Example 1: Refactoring and Simplifying Code**

Before:

```cs
private static string GetLatestBillNumber(ICDSPluginExecutionContext executionContext, IrisISIFAssessment assessment, IrisBulkGenerationFirstBillsApiRequest request)
        {
            Account billNumber = executionContext.OrganizationService.Query<Account>()
                .Select(field => new { field.IrisSuretyCode })
                .WhereAll(surety => surety
                    .Attribute(Account.Fields.Id).IsEqualTo(assessment.IrisSuretyCompanyId.Id))
                .FirstOrDefault();
            string newBillNumber = request.EndDateYear.ToString() + billNumber.IrisSuretyCode + "1";
            return newBillNumber;
        }

```

After:

```cs
string endDateYear = request.EndDateYear.ToString();
string suretyCode = lossReport.GetAliasedValue<string>("surety.iris_suretycode");
string billNumber = endDateYear + suretyCode + "2";
```

**Explanation:**

In the initial example, the **`GetLatestBillNumber`** method is doing a separate query to another table in order to get **`IrisSuretyCode`** and then using a request parameter **`EndDateYear`** that is passed into the signature in order to contstruct a bill number and return it to be assigned. The name of the method is also not accurate anymore because I changed the functionality of that method and negelected to give it another meaningful name. I ended up through the PR process removing the query in a separate method and doing an inner join in the method I will highlight in example 2. This removed the need to even have a separate method that would only construct my bill number field through some string concatination which simplified things.

## **Example 2: Enhancing Code Maintainability through Iterations**

Before:

```cs
private static IrisISIFLossReport FetchLossReportValues(ICDSPluginExecutionContext executionContext, IrisISIFAssessment assessment)
        {
            IrisISIFLossReport lossReport = executionContext.OrganizationService.Query<IrisISIFLossReport>()
                .Select(field => new { field.IrisTotalIndemnityPaymentAmount })
                .WhereAll(report => report
                    .Attribute(IrisISIFLossReport.Fields.IrisISIFReportingPeriodId).IsEqualTo(assessment.IrisISIFReportingPeriodId.Id))
                .OrderByDesc(IrisISIFLossReport.Fields.IrisEventDate)
                .FirstOrDefault();

            return lossReport;
        }

```

After:

```cs
private static IrisISIFLossReport FetchLossReportValues(ICDSPluginExecutionContext executionContext, IrisISIFAssessment assessment)
{
    IrisISIFLossReport lossReport = executionContext.OrganizationService.Query<IrisISIFLossReport>()
        .Select(field => new { field.IrisTotalIndemnityPaymentAmount })
        .WhereAll(report => report
            .Attribute(IrisISIFLossReport.Fields.IrisISIFReportingPeriodId).IsEqualTo(assessment.IrisISIFReportingPeriodId.Id)
            .Attribute(IrisISIFLossReport.Fields.IrisSuretyCompanyId).IsEqualTo(assessment.IrisSuretyCompanyId.Id))
        .InnerJoin<Account>(IrisISIFLossReport.Fields.IrisSuretyCompanyId, Account.Fields.Id, b => b
            .With.Alias("surety")
            .Select(field => new { field.IrisSuretyCode }))
        .OrderByDesc(IrisISIFLossReport.Fields.IrisEventDate)
        .FirstOrDefault();

    return lossReport;
}

```

**Explanation:**

In the initial example, the **`FetchLossReportValues`** method was only getting the **`IrisTotalIndemnityPaymentAmount`** of the latest loss report. Through the iterations of the PR I instead did an inner join in order to get the **`IrisSuretyCode`** from the linked surety so I am only doing one query instead of two queries every time this runs. This will help efficiency as well as the code simplification this allowed in the first example I shared by taking two methods and instead only needing one. 
