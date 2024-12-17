# Week 2 **- Caleb Limb**

### **Project Improvements**
I can't share code from my project, but I'll describe some of the changes:

I focused on where adding a new constant with a specific name would help readability.

Something like this:
```
if (hour > 9 && hour < 17) {
...
}
```
Becomes something like this:
```
const boolean isWorkTime = (hour > 9 && hour < 17);
if (isWorkTime) {
...
}
```

Another area that I focused on improving was consistency of concepts. For example, not using `get` and `fetch` as part of function names that do the same thing. Instead, they shall all be named with `get` and naming collisions will be handled by clarifying what is being gotten or from where.
