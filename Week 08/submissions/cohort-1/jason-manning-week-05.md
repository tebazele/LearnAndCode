# **Week 05: Classes & Systems**

## **Example 1: Improving Class Organization**

Before:

```cs
namespace IRIS.Fiscal.Plugins.UnitTest
{
    using Builders;
    using DLaB.Xrm.Test;
    using DLaB.Xrm.Test.Builders;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Microsoft.Xrm.Sdk;
    using Shared.Proxies;
    using System;

    [TestClass]
    public class SetRecordNamePluginTests
    {
        
        #region Plugin_Should_SetPremiumTaxPeriodName_OnUpdate

        [TestMethod]
        public void Plugin_Should_SetPremiumTaxPeriodName_OnUpdate()
        {
            new Test_Plugin_Should_SetPremiumTaxPeriodName_BeforeCreate().Test();
        }

        private class Test_Plugin_Should_SetPremiumTaxPeriodName_OnUpdate : TestMethodClassBase
        {
            private struct TestData
            {
                public static readonly DateTime currentReportPeriodEndDate = DateTime.Now.AddDays(-1);
                public static readonly string currentPremiumTaxPeriodName = currentReportPeriodEndDate.ToShortDateString();
                public static readonly DateTime targetReportPeriodEndDate = DateTime.UtcNow;
                public static readonly string expectedPremiumTaxPeriodName = targetReportPeriodEndDate.ToShortDateString();
            }

            private struct Ids
            {
                public static readonly Id PremiumTaxPeriodAccountId = new Id<Account>("{7A4161E6-3870-4CE4-AF58-FD5DBD04FCF9}");
            }

            private struct CreatedIds
            {
                public static readonly Id PremiumTaxPeriodId = new Id<IrisPremiumTaxPeriod>("{7E4161E6-3870-4CE4-AF58-FD5DBB04FCF9}");
            }

            protected override void InitializeTestData(IOrganizationService service)
            {
                new CrmEnvironmentBuilder()
                    .WithBuilder<AccountBuilder>(Ids.PremiumTaxPeriodAccountId, b => b
                    .WithName(TestData.currentPremiumTaxPeriodName))

                    .WithEntities<Ids>()
                    .Create(service);
            }

            protected override void Test(IOrganizationService service)
            {
                service = new Builders.OrganizationServiceBuilder(service)
                    .Build();

                var target = new IrisPremiumTaxPeriod
                {
                    Id = Ids.PremiumTaxPeriodAccountId,
                    IrisName = TestData.expectedPremiumTaxPeriodName
                };

                var preImage = new IrisPremiumTaxPeriod
                {
                    Id = Ids.PremiumTaxPeriodAccountId,
                    IrisReportPeriodEndDate = TestData.currentReportPeriodEndDate
                };

                IPluginExecutionContext pluginContext = new PluginExecutionContextBuilder()
                    .WithTarget(target)
                    .WithPreImage(preImage)
                    .WithRegisteredEvent(20, "Update")
                    .Build();

                IServiceProvider serviceProvider = new Builders.ServiceProviderBuilder(service, pluginContext, new DebugLogger())
                    .Build();

                new SetRecordNamePlugin(null, null).Execute(serviceProvider);

                var updatedTarget = serviceProvider.GetTarget<IrisPremiumTaxPeriod>();

                Assert.AreNotEqual(TestData.expectedPremiumTaxPeriodName, TestData.currentPremiumTaxPeriodName);
                Assert.AreEqual(TestData.expectedPremiumTaxPeriodName, updatedTarget.IrisName);
            }
        }
        #endregion Plugin_Should_SetPremiumTaxPeriodName_OnUpdate
    }
}


```

After refactoring:

```cs
namespace IRIS.Fiscal.Plugins.UnitTest
{
    using Builders;
    using DLaB.Xrm.Test;
    using DLaB.Xrm.Test.Builders;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Microsoft.Xrm.Sdk;
    using Shared.Proxies;
    using System;

    [TestClass]
    public class SetRecordNamePluginTests
    {

        #region Plugin_Should_SetPremiumTaxPeriodName_OnUpdate

        [TestMethod]
        public void Plugin_Should_SetPremiumTaxPeriodName_OnUpdate()
        {
            new Test_Plugin_Should_SetPremiumTaxPeriodName_BeforeCreate().Test();
        }

        private class Test_Plugin_Should_SetPremiumTaxPeriodName_OnUpdate : TestMethodClassBase
        {
            private struct TestData
            {
                public static readonly DateTime CURRENT_REPORT_PERIOD_END_DATE = DateTime.Now.AddDays(-1);
                public static readonly string CURRENT_PREMIUM_TAX_PERIOD_NAME = CURRENT_REPORT_PERIOD_END_DATE.ToShortDateString();
                public static readonly DateTime TARGET_REPORT_PERIOD_END_DATE = DateTime.UtcNow;
                public static readonly string EXPECTED_PREMIUM_TAX_PERIOD_NAME = TARGET_REPORT_PERIOD_END_DATE.ToShortDateString();
            }

            private struct Ids
            {
                public static readonly Id PREMIUM_TAX_PERIOD_ACCOUNT_ID = new Id<Account>("{7A4161E6-3870-4CE4-AF58-FD5DBD04FCF9}");
            }

            private struct CreatedIds
            {
                public static readonly Id PREMIUM_TAX_PERIOD_ID = new Id<IrisPremiumTaxPeriod>("{7E4161E6-3870-4CE4-AF58-FD5DBB04FCF9}");
            }

            protected override void InitializeTestData(IOrganizationService service)
            {
                new CrmEnvironmentBuilder()
                    .WithBuilder<AccountBuilder>(Ids.PREMIUM_TAX_PERIOD_ACCOUNT_ID, b => b
                    .WithName(TestData.CURRENT_PREMIUM_TAX_PERIOD_NAME))

                    .WithEntities<Ids>()
                    .Create(service);
            }

            protected override void Test(IOrganizationService service)
            {
                service = new Builders.OrganizationServiceBuilder(service)
                    .Build();

                var target = new IrisPremiumTaxPeriod
                {
                    Id = Ids.PREMIUM_TAX_PERIOD_ACCOUNT_ID,
                    IrisName = TestData.EXPECTED_PREMIUM_TAX_PERIOD_NAME
                };

                var preImage = new IrisPremiumTaxPeriod
                {
                    Id = Ids.PREMIUM_TAX_PERIOD_ACCOUNT_ID,
                    IrisReportPeriodEndDate = TestData.CURRENT_REPORT_PERIOD_END_DATE
                };

                IPluginExecutionContext pluginContext = new PluginExecutionContextBuilder()
                    .WithTarget(target)
                    .WithPreImage(preImage)
                    .WithRegisteredEvent(20, "Update")
                    .Build();

                IServiceProvider serviceProvider = new Builders.ServiceProviderBuilder(service, pluginContext, new DebugLogger())
                    .Build();

                new SetRecordNamePlugin(null, null).Execute(serviceProvider);

                var updatedTarget = serviceProvider.GetTarget<IrisPremiumTaxPeriod>();

                Assert.AreNotEqual(TestData.EXPECTED_PREMIUM_TAX_PERIOD_NAME, TestData.CURRENT_PREMIUM_TAX_PERIOD_NAME);
                Assert.AreEqual(TestData.EXPECTED_PREMIUM_TAX_PERIOD_NAME, updatedTarget.IrisName);
            }
        }
        #endregion Plugin_Should_SetPremiumTaxPeriodName_OnUpdate
    }
}


```

**Explanation:**

I started this refactor by following the Class Organization section on page 136 of chapter 10. Trying to following the ordering of declaring variables first and foremost and then working my way down. I noticed in the examples that they were naming their constants in all caps with underscores in between so I figured since all my initially declared variables were constants essentially I could clean up the naming structure. Cody gave me the same advice on a previous submission and I decided to use the same example unit test I did in week 3 in order to implement those changes. I was unsure on something and I am hoping I can get an answer on it. This unit test class has multiple unit tests laid out the same way as my example and are hidden by regions. I removed them in the example shared here, but what I am unsure of is the SRP. Does having multiple tests within the same class because they all call the same plugin class makes sense, or does that violate the SRP? They could be pulled out into their own .cs file and have their functionality remain the same. I tend to think it does violate the SRP, but I was kind of unclear on that.
