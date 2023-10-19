# **Week 10: Unit Tests & Test-Driven Development - Example**

This README showcases examples of unit tests and test-driven development (TDD) to demonstrate the importance of these practices in creating high-quality, maintainable software.

## **Table of Contents**

- **[Before Unit Tests & TDD](#before-unit-tests--tdd)**
- **[Writing Unit Tests](#writing-unit-tests)**
- **[Test-Driven Development](#test-driven-development)**
- **[After Unit Tests & TDD](#after-unit-tests--tdd)**
- **[Impact of Unit Tests & TDD](#impact-of-unit-tests--tdd)**

## **Before Unit Tests & TDD**

```cs
public class SuretyAuthorizationStatus : PluginBase
    {
        public SuretyAuthorizationStatus(string unsecureConfig, string secureConfig) : base(unsecureConfig, secureConfig)
        {
            RegisterCreateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PostOperation, OnCreateRefreshAuthorizationFieldsForSurety);
            RegisterUpdateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PostOperation, OnUpdateRefreshAuthorizationFieldsForSurety);
            //RegisterDeleteHandler<IrisSuretyApprovalPeriod>(ePluginStage.PreOperation, OnSuretyAuthorizationDelete);
        }

        private void OnCreateRefreshAuthorizationFieldsForSurety(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target, EntityReference createdId)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            string processName = $"{nameof(SuretyAuthorizationStatus)}.{nameof(OnCreateRefreshAuthorizationFieldsForSurety)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            UpdateSuretyAuthorizationStatusAndDates(executionContext, target);

            executionContext.Trace($"Exiting {processName} - Completed");
        }

        private void OnUpdateRefreshAuthorizationFieldsForSurety(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            string processName = $"{nameof(SuretyAuthorizationStatus)}.{nameof(OnUpdateRefreshAuthorizationFieldsForSurety)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            _ = executionContext.PostImage ?? throw new Exception("Missing required post-image.");
            IrisSuretyApprovalPeriod postImage = executionContext.PostImage.ToEntity<IrisSuretyApprovalPeriod>();

            UpdateSuretyAuthorizationStatusAndDates(executionContext, postImage);

            executionContext.Trace($"Exiting {processName} - Completed");
        }

        private void UpdateSuretyAuthorizationStatusAndDates(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
        {
            Account surety = DataHelpers.GetAccount(executionContext, target.IrisSuretyCompanyId,
                field => new
                {
                    field.IrisSuretyAuthorizationStatus,
                    field.IrisSuretyAuthorizationReason,
                    field.IrisAccountClass
                });

            _ = surety ?? throw new Exception("Missing required company record.");

            if (!surety.IrisAccountClass.Contains(new OptionSetValue((int)GlobalEnums.eIrisAccountclasstypes.Carrier)))
            {
                executionContext.Trace($"Exiting - Company is not a Surety.");
                return;
            }

            IrisSuretyApprovalPeriod recentSuretyApprovalPeriod = GetRecentApprovalPeriod(executionContext, target.IrisSuretyCompanyId.Id);

            int suretyStatusNum = (int)recentSuretyApprovalPeriod.Statuscode.Value % 6;

            GlobalEnums.eIrisSuretyauthorizationreasoncode suretyStatusReason = (GlobalEnums.eIrisSuretyauthorizationreasoncode)recentSuretyApprovalPeriod.Statuscode;

            GlobalEnums.eIrisSuretyauthorizationstatuscode suretyStatus = GlobalEnums.eIrisSuretyauthorizationstatuscode.Authorized;
            if (suretyStatusNum > 2 || suretyStatusNum == 0)
            {
                suretyStatus = GlobalEnums.eIrisSuretyauthorizationstatuscode.NotAuthorized;
            }

            surety.IrisSuretyAuthorizationStatus = suretyStatus;
            surety.IrisSuretyAuthorizationReason = suretyStatusReason;

            bool shouldUpdateDatesFromCurrentPeriod = recentSuretyApprovalPeriod.Statuscode != IrisSuretyApprovalPeriod.eStatuscode.Pending && recentSuretyApprovalPeriod.Statuscode != IrisSuretyApprovalPeriod.eStatuscode.Closed;

            if (shouldUpdateDatesFromCurrentPeriod)
            {
                surety.IrisSuretyAuthorizationDate = recentSuretyApprovalPeriod.IrisAuthorizationStartDate;
                surety.IrisSuretyWithdrawRevokeDate = recentSuretyApprovalPeriod.IrisAuthorizationEndDate;
            } else
            {
                RefreshDatesFromPreviousApproval(executionContext, surety, recentSuretyApprovalPeriod.Id);
            }

            executionContext.OrganizationService.Update(surety);
        }

        private IrisSuretyApprovalPeriod GetRecentApprovalPeriod(ICDSPluginExecutionContext executionContext, Guid companyId, Guid? excludedApprovalPeriod = null)
        {
            return executionContext.OrganizationService.Query<IrisSuretyApprovalPeriod>()
                .Select(field => new { field.IrisSuretyCompanyId, field.IrisAuthorizationStartDate, field.IrisAuthorizationEndDate, field.Statuscode, field.Statecode })
                .WhereAll(required => required
                    .Attribute(IrisSuretyApprovalPeriod.Fields.IrisSuretyCompanyId).IsEqualTo(companyId)
                    .Attribute(excludedApprovalPeriod != null, IrisSuretyApprovalPeriod.Fields.Id).IsNotEqualTo(excludedApprovalPeriod))
                .OrderByDesc(IrisSuretyApprovalPeriod.Fields.IrisAuthorizationStartDate)
                .FirstOrDefault();
        }

        private void RefreshDatesFromPreviousApproval(ICDSPluginExecutionContext executionContext, Account surety, Guid excludedApprovalPeriodId)
        {
            IrisSuretyApprovalPeriod previousApprovalPeriod = GetRecentApprovalPeriod(executionContext, surety.Id, excludedApprovalPeriodId);

            if (previousApprovalPeriod != null)
            {
                surety.IrisSuretyAuthorizationDate = previousApprovalPeriod.IrisAuthorizationStartDate;
                surety.IrisSuretyWithdrawRevokeDate = previousApprovalPeriod.IrisAuthorizationEndDate;
            } else
            {
                surety.IrisSuretyAuthorizationDate= null;
                surety.IrisSuretyWithdrawRevokeDate= null;
            }
        }
    }

```

## **Writing Unit Tests**

There were previously no unit tests for this functionality due to a belief that they were not unit-testable. This was unworkable because there was functionality that was not working as intended, and it was difficult to troubleshoot why.

## **Test-Driven Development**

1. I wrote several new unit tests, including the following failing test setting the correct status when multiple child records existed:

```cs
[TestMethod]
public void Plugin_Should_SetSuretyAuthorizationDatesFromLatestRecord_WhenMultipleApprovalPeriodsExist()
{
    new Test_Plugin_Should_SetSuretyAuthorizationDatesFromLatestRecord_WhenMultipleApprovalPeriodsExist().Test();
}

private class Test_Plugin_Should_SetSuretyAuthorizationDatesFromLatestRecord_WhenMultipleApprovalPeriodsExist : TestMethodClassBase
{
    private struct TestData
    {
        public static readonly DateTime firstStartDate = DateTime.UtcNow.AddDays(-50);
        public static readonly DateTime secondStartDate = DateTime.UtcNow.AddDays(-14);
        public static readonly IrisSuretyApprovalPeriod.eStatuscode firstApprovalPeriodStatusReason = IrisSuretyApprovalPeriod.eStatuscode.Withdrawn;
        public static readonly IrisSuretyApprovalPeriod.eStatuscode secondApprovalPeriodStatusReason = IrisSuretyApprovalPeriod.eStatuscode.Active;
        public static readonly DateTime expectedAuthorizationDate = secondStartDate;
    }

    private struct Ids
    {
        public static readonly Id SuretyAccountId = new Id<Account>(Guid.NewGuid());
        public static readonly Id FirstSuretyApprovalPeriodId = new Id<IrisSuretyApprovalPeriod>(Guid.NewGuid());
        public static readonly Id SecondSuretyApprovalPeriodId = new Id<IrisSuretyApprovalPeriod>(Guid.NewGuid());
    }

    protected override void InitializeTestData(IOrganizationService service)
    {
        new CrmEnvironmentBuilder()
            .WithBuilder<AccountBuilder>(Ids.SuretyAccountId, b => b
                .WithAccountClass(GlobalEnums.eIrisAccountclasstypes.Carrier))

            .WithBuilder<IrisSuretyApprovalPeriodBuilder>(Ids.FirstSuretyApprovalPeriodId, b => b
                .WithSurety(Ids.SuretyAccountId)
                .WithStartDate(TestData.firstStartDate)
                .WithEndDate(TestData.secondStartDate)
                .WithStatus(IrisSuretyApprovalPeriod.eStatecode.Inactive)
                .WithStatusReason(TestData.firstApprovalPeriodStatusReason))

            .WithBuilder<IrisSuretyApprovalPeriodBuilder>(Ids.SecondSuretyApprovalPeriodId, b => b
                .WithSurety(Ids.SuretyAccountId)
                .WithStartDate(TestData.secondStartDate)
                .WithStatus(IrisSuretyApprovalPeriod.eStatecode.Active)
                .WithStatusReason(TestData.secondApprovalPeriodStatusReason))

            .WithEntities<Ids>()
            .Create(service);
    }

    protected override void Test(IOrganizationService service)
    {
        service = new Builders.OrganizationServiceBuilder(service)
            .Build();

        var target = new IrisSuretyApprovalPeriod()
        {
            Id = Ids.SecondSuretyApprovalPeriodId,
            IrisSuretyCompanyId = Ids.SuretyAccountId,
            Statuscode = TestData.secondApprovalPeriodStatusReason
        };

        IPluginExecutionContext pluginContext = new PluginExecutionContextBuilder()
            .WithTarget(target)
            .WithRegisteredEvent(40, "Update").WithPostImage(target)
            .Build();

        IServiceProvider serviceProvider = new Builders.ServiceProviderBuilder(service, pluginContext, new DebugLogger())
            .Build();

        new SuretyAuthorizationStatus(null, null).Execute(serviceProvider);

        var surety = service.GetRecord<Account>(Ids.SuretyAccountId);

        Assert.AreEqual(TestData.expectedAuthorizationDate.ToString(), surety.IrisSuretyAuthorizationDate.ToString());
        Assert.IsNull(surety.IrisSuretyWithdrawRevokeDate);
    }
}
```

1. Implement the Square method in the Calculator class to make the test pass:

```cs
public class SuretyAuthorizationStatus : PluginBase
    {
        public SuretyAuthorizationStatus(string unsecureConfig, string secureConfig) : base(unsecureConfig, secureConfig)
        {
            RegisterCreateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PostOperation, OnCreateRefreshAuthorizationFieldsForSurety);
            RegisterUpdateHandler<IrisSuretyApprovalPeriod>(ePluginStage.PostOperation, OnUpdateRefreshAuthorizationFieldsForSurety);
        }

        private void OnCreateRefreshAuthorizationFieldsForSurety(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target, EntityReference createdId)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            string processName = $"{nameof(SuretyAuthorizationStatus)}.{nameof(OnCreateRefreshAuthorizationFieldsForSurety)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            UpdateSuretyAuthorizationStatusAndDates(executionContext, target);

            executionContext.Trace($"Exiting {processName} - Completed");
        }

        private void OnUpdateRefreshAuthorizationFieldsForSurety(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
        {
            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            string processName = $"{nameof(SuretyAuthorizationStatus)}.{nameof(OnUpdateRefreshAuthorizationFieldsForSurety)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            _ = executionContext.PostImage ?? throw new Exception("Missing required post-image.");
            IrisSuretyApprovalPeriod postImage = executionContext.PostImage.ToEntity<IrisSuretyApprovalPeriod>();

            UpdateSuretyAuthorizationStatusAndDates(executionContext, postImage);

            executionContext.Trace($"Exiting {processName} - Completed");
        }

        private void UpdateSuretyAuthorizationStatusAndDates(ICDSPluginExecutionContext executionContext, IrisSuretyApprovalPeriod target)
        {
            Account surety = DataHelpers.GetAccount(executionContext, target.IrisSuretyCompanyId,
                field => new
                {
                    field.IrisSuretyAuthorizationStatus,
                    field.IrisSuretyAuthorizationReason,
                    field.IrisSuretyAuthorizationDate,
                    field.IrisSuretyWithdrawRevokeDate,
                    field.IrisAccountClass
                });

            _ = surety ?? throw new Exception("Missing required company record.");

            if (!surety.IrisAccountClass.Contains(new OptionSetValue((int)GlobalEnums.eIrisAccountclasstypes.Carrier)))
            {
                executionContext.Trace($"Exiting - Company is not a Surety.");
                return;
            }

            IrisSuretyApprovalPeriod recentSuretyApprovalPeriod = GetRecentApprovalPeriod(executionContext, target.IrisSuretyCompanyId.Id);

            int suretyStatusNum = (int)recentSuretyApprovalPeriod.Statuscode.Value % 6;

            GlobalEnums.eIrisSuretyauthorizationreasoncode suretyStatusReason = (GlobalEnums.eIrisSuretyauthorizationreasoncode)recentSuretyApprovalPeriod.Statuscode;

            GlobalEnums.eIrisSuretyauthorizationstatuscode suretyStatus = GlobalEnums.eIrisSuretyauthorizationstatuscode.Authorized;
            if (suretyStatusNum > 2 || suretyStatusNum == 0)
            {
                suretyStatus = GlobalEnums.eIrisSuretyauthorizationstatuscode.NotAuthorized;
            }

            surety.IrisSuretyAuthorizationStatus = suretyStatus;
            surety.IrisSuretyAuthorizationReason = suretyStatusReason;

            bool shouldUpdateDatesFromCurrentPeriod = recentSuretyApprovalPeriod.Statuscode != IrisSuretyApprovalPeriod.eStatuscode.Pending && recentSuretyApprovalPeriod.Statuscode != IrisSuretyApprovalPeriod.eStatuscode.Closed;

            if (shouldUpdateDatesFromCurrentPeriod)
            {
                surety.IrisSuretyAuthorizationDate = recentSuretyApprovalPeriod.IrisAuthorizationStartDate;
                surety.IrisSuretyWithdrawRevokeDate = recentSuretyApprovalPeriod.IrisAuthorizationEndDate;
            } else
            {
                RefreshDatesFromPreviousApproval(executionContext, surety, recentSuretyApprovalPeriod.Id);
            }

            executionContext.OrganizationService.Update(surety);
        }

        private IrisSuretyApprovalPeriod GetRecentApprovalPeriod(ICDSPluginExecutionContext executionContext, Guid companyId, Guid? excludedApprovalPeriod = null)
        {
            return executionContext.OrganizationService.Query<IrisSuretyApprovalPeriod>()
                .Select(field => new { field.IrisSuretyCompanyId, field.IrisAuthorizationStartDate, field.IrisAuthorizationEndDate, field.Statuscode, field.Statecode })
                .WhereAll(required => required
                    .Attribute(IrisSuretyApprovalPeriod.Fields.IrisSuretyCompanyId).IsEqualTo(companyId)
                    .Attribute(IrisSuretyApprovalPeriod.Fields.IrisAuthorizationStartDate).IsNotNull()
                    .Attribute(excludedApprovalPeriod != null, IrisSuretyApprovalPeriod.Fields.Id).IsNotEqualTo(excludedApprovalPeriod))
                .OrderByDesc(IrisSuretyApprovalPeriod.Fields.IrisAuthorizationStartDate)
                .FirstOrDefault();
        }

        private void RefreshDatesFromPreviousApproval(ICDSPluginExecutionContext executionContext, Account surety, Guid excludedApprovalPeriodId)
        {
            IrisSuretyApprovalPeriod previousApprovalPeriod = GetRecentApprovalPeriod(executionContext, surety.Id, excludedApprovalPeriodId);

            if (previousApprovalPeriod != null)
            {
                surety.IrisSuretyAuthorizationDate = previousApprovalPeriod.IrisAuthorizationStartDate;
                surety.IrisSuretyWithdrawRevokeDate = previousApprovalPeriod.IrisAuthorizationEndDate;
            } else
            {
                surety.IrisSuretyAuthorizationDate = null;
                surety.IrisSuretyWithdrawRevokeDate = null;
            }
        }
    }
```

## **Impact of Unit Tests & TDD**

The introduction of unit tests led to the following improvements in our code base and the process of creating it:

- They ensure that all different scenarios/statuses are correctly being set by the plugin code.
- The test suite makes it easier to identify and fix bugs, as any changes that introduce issues will cause the tests to fail.
- Writing the unit tests first required us to think of all the edge cases we wanted to solve, and provided a framework for refactoring the code in such a way that all the requirements were met with certainty.
- The presence of unit tests encourages a modular design that facilitates easier testing and maintenance of the code.

These changes have made the code more reliable, maintainable, and robust, showcasing the importance of unit tests and test-driven development in ensuring high-quality software.
