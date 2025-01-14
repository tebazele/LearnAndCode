# Week 7 **- Caleb Limb**

### **Project Improvements**
There are numerous cases in the last code base I was working on where a function might return `null` or `undefined`. Looking at the code, I can see that the code that handles these functions has to become quite wordy. Several developers on the team have opted to us `if (object) {…}` instead of `if (object !== null && object !== undefined) {…}` in an effort to make the code cleaner. However, this has caused several issues. For example, `0` evaluates to `false` when the developer is expecting `true`.

If I were to improve this code, I would see how I could make it so that the functions can’t return `null` or `undefined`. That way the code that calls these functions does not have to check if what it gets is null. The code can be written in such a way that situations that would have resulted in returning `null` can handle or throw errors accordingly.
