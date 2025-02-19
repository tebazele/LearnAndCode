# Alihan Baysal - Week 2

Happy week 2 everyone. I am using my daily leet code 2 scraper program for my this weeks homework. 

Here is the first example that I've: 
My logic in this GetDailyQuestion method is that I want to load the page and get the title of the leet code question.

```c#
public QuestionModel GetDailyQuesiton() 
{
    var page = new HtmlWeb().Load("https://leetcodepotd.vercel.app/");
    var t = page.QuerySelectorAll("div");
    
    return new QuestionModal();    
}
```

This is how I modified my code in order to follow the CleanCode standards:

```c#
    public Question? GetDailyQuesiton() 
    {
        string URL = "https://leetcodepotd.vercel.app/";
        HtmlDocument? htmlDocument = new HtmlWeb().Load("URL");

        if (htmlDocument == null) return null;

        IList<HtmlNode>? title = htmlDocument.QuerySelectorAll("div");
        
        if (title == null) return null;

        return new Question();    
    }
```
I also added some null checks to my code, before I was just counting on that they won't be null. I am also rectracting the html of a page not just the page itself so it seems like naming it htmlDocument was the right choice, I also stopped using single letter variable names.

These changes hugely positively impacted my codes quality because now I can just know what I am actually getting from the web page and I don't have to guess what "t" means in Question. I also realised that there is no reason to have my question class named QuestionModel just because its a data model. It makes no sense. This also cleaned my code a lot! My last change was to remove the hardcoded daily leetcode url and make it a constant value. So that in the future if i need to change that url I can change it from one place. I feel like reading Clean Code is making me a better programmer already.