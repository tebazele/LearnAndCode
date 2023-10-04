# **Week 10: Unit Tests & Test-Driven Development**

## **Table of Contents**

- **[Writing Unit Tests](#writing-unit-tests)**
- **[Impact of Unit Tests](#impact-of-unit-tests)**

## **Writing Unit Tests**

```cs
namespace IRIS.Compliance.Plugins.UnitTest
{
    using Builders;
    using DLaB.Xrm.Test;
    using DLaB.Xrm.Test.Builders;
    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Microsoft.Xrm.Sdk;
    using Shared.Proxies;
    using System;

    [TestClass]
    public class UpdateCoverageEffectiveDatePluginTests
    {
        #region Jurisdiction_Effective_Date_Should_NotBeUpdatedIfItExistsInTheTarget

        [TestMethod]
        public void Jurisdiction_Effective_Date_Should_NotBeUpdatedIfItExistsInTheTarget()
        {
            new Test_Jurisdiction_Effective_Date_Should_NotBeUpdatedIfItExistsInTheTarget().Test();
        }

        private class Test_Jurisdiction_Effective_Date_Should_NotBeUpdatedIfItExistsInTheTarget : TestMethodClassBase
        {
            private struct TestData
            {
                public static readonly DateTime? TargetEffectiveDate = DateTime.Now.Date.AddDays(0);
                public static readonly DateTime? PreImageEffectiveDate = DateTime.Now.Date.AddDays(0);
                public static readonly DateTime? TargetJurisdictionEffectiveDate = DateTime.Now.Date.AddDays(1);
                public static readonly DateTime? PreImageJurisdictionEffectiveDate = DateTime.Now.Date.AddDays(0);
            }

            private struct Ids
            {
                public static readonly Id CoverageId = new Id<IrisCoverage>("{FE982F11-97F0-4A07-A921-139F0CBC100F}");
            }

            private struct CreateIds
            {

            }

            protected override void InitializeTestData(IOrganizationService service)
            {
                new CrmEnvironmentBuilder()
                    .WithBuilder<CoverageBuilder>(Ids.CoverageId, b => b
                        .WithEffectiveDate(TestData.PreImageEffectiveDate)
                        .WithJurisdictionEffectiveDate(TestData.PreImageJurisdictionEffectiveDate))
                    .WithEntities<Ids>()
                    .Create(service);
            }

            protected override void Test(IOrganizationService service)
            {
                service = new Builders.OrganizationServiceBuilder(service)
                    .Build();

                var target = new IrisCoverage
                {
                    IrisEffectiveDate = TestData.TargetEffectiveDate,
                    IrisJurisdictionEffectiveDate = TestData.TargetJurisdictionEffectiveDate,
                };

                var preImage = new IrisCoverage
                {
                    Id = Ids.CoverageId,
                    IrisJurisdictionEffectiveDate = TestData.PreImageJurisdictionEffectiveDate,
                };

                var pluginContext = new PluginExecutionContextBuilder()
                    .WithTarget(target)
                    .WithPreImage(preImage)
                    .WithRegisteredEvent(20, "Update")
                    .Build();

                var serviceProvider = new Builders.ServiceProviderBuilder(service, pluginContext, new DebugLogger())
                    .Build();

                // Test
                new UpdateCoverageEffectiveDate(null, null).Execute(serviceProvider);

                // Assert
                var updatedTarget = serviceProvider.GetTarget<IrisCoverage>();
                Assert.AreNotEqual(updatedTarget.IrisJurisdictionEffectiveDate, TestData.PreImageJurisdictionEffectiveDate);
                Assert.AreEqual(updatedTarget.IrisJurisdictionEffectiveDate, TestData.TargetJurisdictionEffectiveDate);
            }
        }

        #endregion Jurisdiction_Effective_Date_Should_NotBeUpdatedIfItExistsInTheTarget
```

## **Impact of Unit Tests**

The introduction of unit tests have led to the following improvements in the code:

- This unit test validates that if the jurisdiction effective date is being added by the user then the logic of the plugin should not set the jurisdiction effective date and instead it should be set based on the target as the user has set it themselves.
  
I do not have any work I am currently doing were I could set up tests before hand, work on a feature, and then make the tests pass with production code. The work I am currently doing involves working through the low code method of implementing logic changes. I have instead provided one of five unit tests I wrote for a plugin that I created in the past. 

These changes have made the code more reliable, maintainable, and robust, showcasing the importance of unit tests and test-driven development in ensuring high-quality software.
