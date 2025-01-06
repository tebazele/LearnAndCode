# **Week 13: Concurrency & Performance - Examples**

This README provides a couple examples of parallelism and concurrency in the application. The first example is a parallel foreach loop that is used to generate data for a yard sheet. The second example is a method that utilizes async/await to retrieve data from the database.

## **Example 1**

```cs
Parallel.ForEach(lotsModels, lot =>
{
    var thisLotReceiveRecords = receiveRecords.Where(receive => receive.LotId == lot.LotId).ToList();
    var averageDateIn = _historyService.GetAverageDateIn(thisLotReceiveRecords);
    var daysOnFeed = _historyService.GetAvgDaysOnFeed(averageDateIn, currentDate);
    yardSheetLotDataDict.TryAdd(lot.LotId, new YardSheetLotData()
    {
        Owner = lot.Owner.Name,
        LotName = lot.Name,
        Sex = lot.Sex.Name,
        AverageDateIn = averageDateIn,
        IncomingPayWeight = thisLotReceiveRecords.Sum(record => record.PayWeight) / thisLotReceiveRecords.Sum(record => record.HdCount),
        CurrentWeight = lot.LotAverageWeight,
        DaysOnFeed = daysOnFeed
    });
});
```

**Explanation:**

In this first example, a **`Parallel.ForEach`** method is used to process a list of lots in parallel and to add the processed data to a dictionary for a yard sheet. Yard sheets are becoming crucial to the feedlot's performance, and generating this data in parallel can lead to significant performance improvements.

## **Example 2**

```cs
public virtual async Task<List<TModel>> ODataGetList<TModel>(string include = null, ODataQueryOptions<T> queryOptions = null)
{
    return _mapper.Map<List<T>, List<TModel>>(await _crudBaseRepository.ODataGetList(include, queryOptions));
}
```

**Explanation:**

This **`ODataGetList`** method utilizes async/await when retrieving data from the database to free up its thread for other tasks while the data is being retrieved. This way, work that is being processed elsewhere in the application doesn't have to wait on the data retrieval to complete.
