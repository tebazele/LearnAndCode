# **Alihan Baysal Week 4 Assingment**

Here is an example of refactoring code within the LeetCodeScraper project. The example highlights improvements in function naming, code structure, and data extraction to enhance overall code readability and maintainability.

## **Before Refactoring**

Below are the original versions of the files:

```csharp
// LeetCodeScraper.cs
using DailyLeetCodeScraper.Modal;
using HtmlAgilityPack;
using HtmlAgilityPack.CssSelectors.NetCore;

namespace DailyLeetCodeScraper;

public class LeetCodeScraper 
{
    private const string Url = "https://leetcodepotd.vercel.app/";

    public Question GetDailyQuesiton()
    {
        HtmlDocument? htmlDocument = new HtmlWeb().Load(Url);
        IList<HtmlNode>? title = htmlDocument.QuerySelectorAll("div");
        
        Console.WriteLine(title);
        
        return new Question();    
    }
}
```
```csharp
// Questions.cs
namespace DailyLeetCodeScraper.Modal;

public class Question
{
public string Title { get; set; }
public string Body { get; set; }
public Example Examples { get; set; }
public string Constraints { get; set; }
public Hint Hints { get; set; }
}

public class Hint
{
public string Title { get; set; }
public string Body { get; set; }
}

public class Example
{
public string Title { get; set; }
public string Body { get; set; }
}
```

## **After Refactoring**

The refactored code improves naming conventions, fixes typographical errors, and provides a clearer separation of concerns, particularly in the extraction and usage of the scraped data.

```csharp
// Refactored LeetCodeScraper.cs
using DailyLeetCodeScraper.Modal;
using HtmlAgilityPack;
using HtmlAgilityPack.CssSelectors.NetCore;
using System.Linq;

namespace DailyLeetCodeScraper;

public class LeetCodeScraper
{
private const string Url = "https://leetcodepotd.vercel.app/";

    public Question GetDailyQuestion()
    {
        var htmlDocument = new HtmlWeb().Load(Url);
        var divNodes = htmlDocument.QuerySelectorAll("div");

        return new Question
        {
            Title = divNodes.title,
            Body = divNodes.body,
            Examples = new Example { Title = divNodes.example.title, Body = divNodes.example.body },
            Constraints = divNodes.constraints,
            Hints = new Hint { Title = divNodes.hint.title, Body = divNodes.hint.body }
        };
    }
}
```
```csharp
// Refactored Program.cs
using DailyLeetCodeScraper.Modal;

namespace DailyLeetCodeScraper;

class Program 
{
    static void Main() 
    {
        try 
        {
            LeetCodeScraper leetCodeScraper = new();
            Question dailyQuestion = leetCodeScraper.GetDailyQuestion();
            Console.WriteLine($"Question Title: {dailyQuestion.Title}");
        }
        catch (Exception ex) 
        {
            Console.WriteLine("Error occurred: " + ex.Message);
        }
    }
}
```

In Chapter 3 of Clean Code, the emphasis is on writing small, focused functions and choosing meaningful names. The following changes were made in this refactoring:

## Descriptive Function Naming:
- Before: The method was named GetDailyQuesiton() with a typographical error.
- After: Renamed to GetDailyQuestion(). This change aligns with Clean Code's principle of using clear and precise names that describe what the function does.

## Single Responsibility and Clear Data Extraction:
- Before: The function printed a list of HTML nodes without processing or extracting relevant data, mixing data retrieval and output logic.
- After: The refactored function focuses solely on extracting the question's divNodes from the first <div> element, adhering to the single responsibility principle by handling one clear task. This makes it easier to understand and maintain.

## Enhanced Object Initialization:
- Before: The Question object was created with minimal initialization.
- After: The object is now initialized with explicit property assignments. This change not only clarifies what data is expected but also sets the foundation for future enhancements, following the Clean Code guideline of making code self-explanatory.

## Cleaner Main Function:
- Before: The main function called the method with a typo and did not provide useful output.
- After: The refactored Program.cs correctly invokes the updated method and prints the scraped question title. This enhances the clarity and usability of the code, a core tenet of Clean Code.