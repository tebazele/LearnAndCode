# **Week 13: Concurrency & Performance**

## **Table of Contents**

- **[Example 1: Using Parallelism for Performance Improvement](#example-1-using-parallelism-for-performance-improvement)**

## **Example 1: Using Parallelism for Performance Improvement**

Before:

```cs
IList<Account> sureties = GetSuretiesWithLossReportingRequirements(executionContext);

foreach (Account surety in sureties)
{
    IrisISIFLossReport irisLossReport = new IrisISIFLossReport
    {
        IrisISIFReportingPeriodId = request.Target,
        IrisSuretyCompanyId = surety
    };

    executionContext.OrganizationService.Create(irisLossReport);
}

```

**Explanation:**

In this example, **`GetSuretiesWithLossReportingRequirements`** returns an IList of accounts known as a surety. It then loops through each surety that is returned and creates another record called a loss report that is empty except for linking it to two parent records. The surety it is linked to and the reporting period it is linked to. There is a two minute timeout on this one api execution which makes it not very scalable, however, the likelihood of scaling more is not very likely at all. It currently works under the two minute timeout. If concurrency could happen here this would drastically cut down on the time it takes to create these reports and virtually eliminate the possibility of hitting the two minute timeout as they would all be created at the same time.
