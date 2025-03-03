```ts
const getWorksets = (lot: IProcessingLot) => {
    // each of these are several lines of code > 5 lines
    const filterStatus = ...
    const filteredWorksets: IProcessingWorkset[] = ...
    const sortedWorksets = ...
    return sortedWorksets 
};
```

Each piece here (filterStatus, filteredWorksets, and sortedWorksets) were built upon each other, but the issue is that they are all essentially functions being passed into the next. This could be cleaned up in this way:

```ts 
const getWorksets = (lot: IProcessingLot) => {
    const filterStatus = filterStatus();
    const filteredWorksets: IProcessingWorkset[] = filterWorksets(lot: IProcessingLot, filterStatus);
    const sortedWorksets = sortingWorksets(filteredWorksets);
    return sortedWorksets; 
};
```

According to my understanding, this is what the book is asking for (over the implementation that we saw at the top). I feel like filteredWorksets is a kind of nasty function and it is weird that we have to build all of them upon each other (I think I am missing something). I like that it is a little cleaner though with that code. I think I could defintely improve it though. 

Another way that it could be done is something like this: 

```ts 

const sortWorksets = (...props) => {
};

const filterWorksets = (...props)  => {
};

const getWorksets = (lot: IProcessingLot) => {
    const filterStatus = ...;

    const filteredWorksets = filterWorksets(...props);

    return sortWorksets(filteredWorksets);
}
```

I think that this is a better version built off of what Uncle Bob was talking about. I think that the problem for me here is that it took a while to get to this point and the other code I understood what was going on. I think that it is important to find that balance of breaking things down and taking the time to really deep dive into something that doesn't need it. 

I didn't get into the minor details because they didn't matter, which is why I just used '...props' at the end. I think that in this case we break some of the rules Uncle Bob talked about, because we have a triad passsed down (not shown in the snippet). He would prefer the last implementation I think though than the previous two. It could probably be broken down even further, but I am not sure how to proceed. 