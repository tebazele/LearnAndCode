# **Week 4: Code Review**

## **Table of Contents**

- **[Before Code Review](#before-code-review)**
- **[Feedback from Code Review](#feedback-from-code-review)**
- **[After Implementing Feedback](#after-implementing-feedback)**
- **[Code Review Impact](#code-review-impact)**

## **Before Code Review**

```cs
// Sample code before code review
foreach (ManualFeedingSheetPdfFeedingsModel feedEntry in feedEntries)
{
    if (feedEntry.FeedCallScheduledAmount <= 1100)
    {
        feedEntry.FirstFeeding = feedEntry.FeedCallScheduledAmount;
    }
    else if (feedEntry.FeedCallScheduledAmount >= 1110 && feedEntry.FeedCallScheduledAmount <= 2280)
    {
        int splitFeedCallAmount = feedEntry.FeedCallScheduledAmount / 2;
        int firstFeeding = (int)Math.Ceiling(splitFeedCallAmount / 10.0) * 10;
        int secondFeeding = feedEntry.FeedCallScheduledAmount - firstFeeding;
        feedEntry.FirstFeeding = firstFeeding;
        feedEntry.SecondFeeding = secondFeeding;
    }
    else
    {
        int splitFeedCallAmount = feedEntry.FeedCallScheduledAmount / 3;
        int firstFeeding = (int)Math.Ceiling(splitFeedCallAmount / 10.0) * 10;
        int remainingFeed = feedEntry.FeedCallScheduledAmount - firstFeeding;
        int splitRemainingFeed = remainingFeed / 2;
        int secondFeeding = (int)Math.Ceiling(splitRemainingFeed / 10.0) * 10;
        int thirdFeeding = remainingFeed - secondFeeding;
        feedEntry.FirstFeeding = firstFeeding;
        feedEntry.SecondFeeding = secondFeeding;
        feedEntry.ThirdFeeding = thirdFeeding;
    }
}
```

## **Feedback from Code Review**

1. Where are these numbers coming from (1100, 1110, 2280)? You should not use the raw number but make them constant with descriptive names so we know what the number means
2. why are you dividing by ten and then multiplying by 10? Is this to round to the nearest 10?
3. It might be a little more future-proof if you handle the gap between 1100 and 1110 in the first two cases so first check could be something like "<= wellNamedCutoffConstant" then the second check "> wellNamedCutoffConstant"

## **After Implementing Feedback**

```cs
// Sample code after implementing feedback from code review
foreach (ManualFeedingSheetPdfFeedingsModel feedEntry in feedEntries)
{
    if (feedEntry.FeedCallScheduledAmount <= firstFeedingThreshold)
    {
        feedEntry.FirstFeeding = feedEntry.FeedCallScheduledAmount;
    }
    else if (feedEntry.FeedCallScheduledAmount > firstFeedingThreshold && feedEntry.FeedCallScheduledAmount <= secondFeedingThreshold)
    {
        int splitFeedCallAmount = feedEntry.FeedCallScheduledAmount / 2;
        int firstFeeding = RoundUpToNearestTen(splitFeedCallAmount);
        int secondFeeding = feedEntry.FeedCallScheduledAmount - firstFeeding;
        feedEntry.FirstFeeding = firstFeeding;
        feedEntry.SecondFeeding = secondFeeding;
    }
    else
    {
        int splitFeedCallAmount = feedEntry.FeedCallScheduledAmount / 3;
        int firstFeeding = RoundUpToNearestTen(splitFeedCallAmount);
        int remainingFeed = feedEntry.FeedCallScheduledAmount - firstFeeding;
        int splitRemainingFeed = remainingFeed / 2;
        int secondFeeding = RoundUpToNearestTen(splitRemainingFeed);
        int thirdFeeding = remainingFeed - secondFeeding;
        feedEntry.FirstFeeding = firstFeeding;
        feedEntry.SecondFeeding = secondFeeding;
        feedEntry.ThirdFeeding = thirdFeeding;
    }
}
```

## **Code Review Impact**

The code review process helped to increase the readability of the code by making the following changes:

1. Added the constants firstFeedingThreshold and secondFeedingThreshold to replace raw numbers.
2. Added a method to round up to the nearest 10
3. Handled the gap between firstFeedingThreshold and secondFeedingThreshold.

I would have preferred to create functions hese three cases, but I was unable to do so since three values in feedEntry are potentially being updated, and I was unsure how to do so without updating the feedEntry object inside the function.
