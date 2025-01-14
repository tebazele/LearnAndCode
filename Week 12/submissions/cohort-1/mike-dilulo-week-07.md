***Error Handling***

***BEFORE CODE***

        private static string GenerateIC211ReportRecordName(ICDSPluginExecutionContext executionContext, IrisIC211Report target)
        {
            EntityReference surety = target.IrisSuretyCompanyId;
            string suretyCode = DataHelpers.GetSuretyCode(executionContext, surety);
            EntityReference reportingPeriod = target.IrisReportingPeriodId;
            string reportingPeriodEndDateAsString = DataHelpers.GetIC211ReportingPeriodEndDate(executionContext, reportingPeriod);

            string recordName = suretyCode;

            if (!string.IsNullOrEmpty(reportingPeriodEndDateAsString))
            {
                recordName += $" | {reportingPeriodEndDateAsString}";
            }

            return recordName;
        }

***AFTER CODE***
        private static string GenerateIC211ReportRecordName(ICDSPluginExecutionContext executionContext, IrisIC211Report target)
        {
            try
            {
                EntityReference surety = target.IrisSuretyCompanyId;
                string suretyCode = DataHelpers.GetSuretyCode(executionContext, surety);
                EntityReference reportingPeriod = target.IrisReportingPeriodId;
                string reportingPeriodEndDateAsString = DataHelpers.GetIC211ReportingPeriodEndDate(executionContext, reportingPeriod);

                string recordName = suretyCode;

                if (!string.IsNullOrEmpty(reportingPeriodEndDateAsString))
                {
                    recordName += $" | {reportingPeriodEndDateAsString}";
                }

                return recordName;

            } catch (FaultException<OrganizationServiceFault>)
            {
                throw new InvalidPluginExecutionException("Something went wrong, please try again");

            _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

            var processName = $"{nameof(SetRecordNamePlugin)}.{nameof(GenerateIC211ReportRecordName)}";
            executionContext.Trace($"Entered {processName}");

            _ = target ?? throw new ArgumentNullException(nameof(target));

            executionContext.Trace($"Exiting - {processName} - Had errors and excited without finishing the process");

            }
        }

CHANGES MADE:
• Added proper exception handling using try-catch blocks.
• Introduced the trace log into the error so the proper message would display when an error occured
• Implemented logging for better troubleshooting and monitoring using the trace log that is implemented


IMPACT OF CHANGES:
The changes made to the project have led to the following improvements in error handling:
	• The plugin has used proper error handling with try catch blocks, handling the error gracefully
	• With dynamics I could see how it could be easier to read despite it being jumbled. While some plugins are small, others are much larger, and it's tough to see where error handlers are being implemented in the application
	• Implementing logging allows for better troubleshooting and monitoring of potential issues.
	
These changes have made the code more resilient and adherent to best practices, showcasing the importance of error handling in ensuring high-quality software. Throughout my time on the project, we have gone away from error handling because we generally just go in and fix the issue. I would have to sit with my mentor and discuss more about it.


While there isn't a lot of implementation of error handling in the code (because we generally just fix it), there were some key takeaways from this week chapter I would like to briefly mention:

	1. Always make sure to use exceptions rather than error codes
		a. This made the code very cluttered having an 'if' statement checking for every single error code. It made it convoluted and hard to read
		b. Try Catch blocks allow you to try the piece of code that you want to run and catch the error gracefully after you have determined how you want to handle it
	2. Using TDD, you can improve the code and error handling
		a. By taking this approach, you would write your tests first, testing for multiple (or all depending on the size of the test file) before you write a block of code. That way when the time comes to write code, you know what exceptions to look out for. Writing these tests essentially forces the exceptions
	3. Don't use a null value to check for an error
		a. This is often times confusing, you shouldn't catch nulls
		b. Always when you can, define the special cases in which to throw an exception.
			i. Small example could be: you have two numbers added together, what happens when you put a letter in there or a special character.
  4. Do not return null, this is often times confusing
  5. When I was going through a bootcamp back in 2019, we built an exception class that the main class had extended to be able to have access to the different methods we wrote.
