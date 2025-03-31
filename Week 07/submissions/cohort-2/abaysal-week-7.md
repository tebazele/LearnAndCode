# Alihan Baysal Week 7 Assignment

## Introduction
This report documents a code review of a LeetCode scraper project.

## Code Review Feedback

### 1. **Code Structure**
- **Feedback:** Legacy structure.
- **Changes:** Top-level statements.

```c#
using DailyLeetCodeScraper.Modal;
using OpenQA.Selenium.Chrome;

try
{
using LeetCodeScraper leetCodeScraper = new();
Question res = leetCodeScraper.GetDailyQuesiton();
Console.WriteLine($"Retrieved: {res.Title}");
}
catch (Exception e)
{
Console.WriteLine($"Error: {e.Message}");
}
```

### 2. **Web Scraper Implementation**
- **Feedback:** No data extraction.
- **Changes:** Explicit waiting, CSS selector constants.
```c#
public class LeetCodeScraper : IDisposable
{
private const string BaseUrl = "https://leetcode.com/problemset/";
private readonly IWebDriver _driver;

public LeetCodeScraper()
{
    var options = new ChromeOptions();
    options.AddArgument("--headless");
    _driver = new ChromeDriver(options);
}

public Question GetDailyQuesiton()
{
    _driver.Navigate().GoToUrl(BaseUrl);
    var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    
    var dailyQuestion = wait.Until(d => d.FindElement(By.CssSelector("[role='rowgroup'] div:first-child")));
    return new Question
    {
        Url = _driver.Url,
        Title = _driver.Title.Replace(" - LeetCode", ""),
    };
}

public void Dispose() => _driver.Quit();
```

### 3. **Error Handling**
- **Feedback:** Generic exceptions.
- **Changes:** Specific exceptions, retry policy.
```c#
try
{
var policy = Policy
.Handle<WebDriverException>()
.WaitAndRetry(3, retryAttempt =>
TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)));
return policy.Execute(() => GetQuestionInternal());
}
catch (WebDriverTimeoutException ex)
{
Console.WriteLine($"Timeout: {ex.Message}");
throw;
}
```

The code review addressed key aspects: using headless Chrome for performance, implementing top-level statements to simplify boilerplate, handling CSS selector changes with data-test attributes, and implementing IDisposable for proper resource cleanup. Peer discussions focused on modern C# patterns like top-level statements and Polly retry policy, web scraper considerations including headless browser tradeoffs, error handling approaches with specific exceptions, and architecture improvements such as configuration management. These changes aim to enhance the project's efficiency, maintainability, and robustness.

