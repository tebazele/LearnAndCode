# Week 2 **- Caleb Limb**

### **Project Improvements**
I can't share the code here but the main improvements that I made to my project this week revolve around avoiding side effects and command query separation.

There were several functions that I rewrote simply by splitting it into two functions, one for the conditional logic and one for the execution.

```
doThing() {
  if (can-do-thing) {
    do-thing
  }
}
```
becomes
```
canDoThing() { 
    return can-do-thing
}
doThing() {
    do-thing
}
```
Of course, can-do-thing and do-thing are many lines of code and so the improvement actually helps with readability.
