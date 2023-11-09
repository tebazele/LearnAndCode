# **Week 13: Concurrency & Performance - Jeff Maughan**

This README provides examples related to concurrent programming and performance optimization, demonstrating how applying the principles learned from Clean Code and other resources can result in improvements to your codebase.

## **Table of Contents**

- **[Example 1: Using Parallelism for Performance Improvement](#example-1-using-parallelism-for-performance-improvement)**
- **[Example 2: Implementing Thread-Safe Queries](#example-2-implementing-thread-safe-queries)**
- **[Example 3: Caching for Performance Optimization](#example-3-caching-for-performance-optimization)**

## **Example 1: Using Parallelism for Performance Improvement**

Example:

![Alt text](resources/jeff-maughan-coverage-cloudflow.png)

**Explanation:**

In this cloudflow, we get all the coverages that need to have their status updated each morning, and then for each one we call an api that updates it to the correct status based on the effective and expiration dates on that record. Because we are removing any duplicate records that we pass in to that loop, we can turn on the concurrency control so that they get processed more efficiently in the flow, drastically reducing the processing time for this scheduled flow. Making sure we didn't max out the concurrency and that there was no possibility the same coverage records would be updated at the same time allows us to safely enable the multi-threading feature in this cloudflow.

## **Example 2: Implementing Thread-Safe Queries**

Example:

```cs
private static IList<Guid> FetchAliasedAccountIds(ICDSExecutionContext executionContext, string name, string fein, string uiNumber)
{
    _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

    string processName = $"{nameof(EmployerSearchAPI)}.{nameof(FetchAliasedAccountIds)}";
    executionContext.Trace($"Entered {processName}");

    if (fein is null && name is null && uiNumber is null)
    {
        executionContext.Trace($"Exiting {processName} - No match criteria provided.");
        return new List<Guid>();
    }

    IList<Guid> aliasedIds = new List<Guid>();

    if (!(fein is null) || !(uiNumber is null))
    {
        aliasedIds = executionContext.OrganizationService.Query<Account>()
        .Select(field => new { field.Id })
        .With.DatabaseLock(false)
        .With.UniqueRecords()
        .InnerJoin<IrisCompanyAlias>(Account.Fields.Id, IrisCompanyAlias.Fields.IrisAliasOf, alias => alias
                .WhereAny(attribute => attribute
                    .Attribute(fein != null, IrisCompanyAlias.Fields.IrisAliasValue).IsEqualTo<string>(fein)
                    .Attribute(uiNumber != null, IrisCompanyAlias.Fields.IrisAliasValue).IsEqualTo<string>(uiNumber)))
        .RetrieveAll()
        .Select(a => a.Id)
        .ToList();
    }

    if (!string.IsNullOrEmpty(name))
    {
        IList<Guid> aliasedNameIds = executionContext.OrganizationService.Query<Account>()
        .Select(field => new { field.Id })
        .With.DatabaseLock(false)
        .With.UniqueRecords()
        .With.RecordLimit(25)
        .InnerJoin<IrisCompanyAlias>(Account.Fields.Id, IrisCompanyAlias.Fields.IrisAliasOf, alias => alias
            .WhereAll(attribute => attribute
                .Attribute(name != null, IrisCompanyAlias.Fields.IrisAliasValue).IsLike(name)))
        .RetrieveAll()
        .Select(a => a.Id)
        .ToList();

        aliasedIds = aliasedIds.Union(aliasedNameIds).ToList();
    }

    return aliasedIds;
}

```

**Explanation:**

In this example, the **`FetchAliasedAccountIds`** method builds a query that uses a "dirty read", or in other words does not create a lock on the database. This is important because there are other operations happening simultaneously against that table, including create and write transactions and this read query is not critical to have a lock on the db, and therefore allows those other higher priority transactions to complete without causing timeouts in our application.

## **Example 3: Caching for Performance Optimization**

Example:

```cs
private static IEnumerable<IrisDataChangeType> GetDataChangeTypes(ICDSExecutionContext executionContext, TimeSpan? cacheTimeout)
{
    _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

    string processName = $"{nameof(InstructionsHelper)}.{nameof(GetDataChangeTypes)}";
    executionContext.Trace($"Entered {processName}");

    if (executionContext.Cache != null && cacheTimeout?.TotalSeconds > 0 && executionContext.Cache.Exists(processName))
    {
        executionContext.Trace($"Exiting {processName} - Returning cached value");
        IEnumerable<Entity> cachedRecords = executionContext.Cache.Get<IEnumerable<Entity>>(processName);
        return cachedRecords.Select(record => record.ToEntity<IrisDataChangeType>());
    }

    IList<IrisDataChangeType> records = executionContext.ElevatedOrganizationService.Query<IrisDataChangeType>()
        .Select(field => new
        {
            field.Id,
            field.IrisName,
            field.IrisSourceTableTypeCode,
            field.IrisTargetTableTypeCode,
            field.IrisNCCISubmissionTypeCode,
            field.IrisNCCITriplicateCode,
            field.IrisISOMTCCode,
            field.IrisDataChangeElementFiltering,
            field.IrisAllowAdditionalAddressCreation,
            field.IrisAllowChildRecordLinking,
            field.IrisAllowCreate,
            field.IrisAllowAutoCreation,
            field.IrisAllowUpdate,
            field.IrisAllowAutoUpdate,
            field.IrisAllowUserEdit,
            field.IrisNextProcessTypeCode,
            field.IrisNextCloudFlowId,
            field.IrisNextDataChangeTypeId,
            field.IrisInitiateProcessForEachPC2,
            field.IrisInitiateProcessForEachIBRMember,
            field.IrisInitiateForEachExistingCoverageRecord,
            field.IrisNextProcessAutomaticExecution,
            field.IrisVerifyAndLinkCarrier,
            field.IrisVerifyAndLinkClaimsAdmin,
            field.IrisLinkAdditionalInsuredToPrimaryInsured,
            field.IrisLinkCompanyToCoverage,
            field.IrisTeamassignment,
            field.IrisSetNCCIDeletionFlag
        })
        .WhereAll(datachangetype => datachangetype.IsActive())
        .RetrieveAll();

    executionContext.Trace($"{processName} - Retrieved {records.Count} records.");
    if (executionContext.Cache != null && cacheTimeout?.TotalSeconds > 0 && records.Count > 0)
    {
        executionContext.Trace($"{processName} - Adding records to cache");
        executionContext.Cache.Add<IEnumerable<Entity>>(processName, records, cacheTimeout.Value);
    }

    executionContext.Trace($"Exiting {processName} - Completed.");
    return records;
}

```

**Explanation:**

In this example, we are retrieving configuration records for help with doing data validation and processing. Rather than hit the database each time we need to validate a record, we are checking for a list of cached records to improve performance.
