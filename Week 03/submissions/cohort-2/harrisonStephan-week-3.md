I have been using AI tools in my development flow for almost a year now and I am a big believer in it. I think that it is a powerful tool that will only help us accomplish more if used correctly.  

```ts
export interface INumericalOperations {
    add(a: number, b: number): number;
    subtract(a: number, b: number): number;
    multiply(a: number, b: number): number;
    divide(a: number, b: number): number; 
}

export const bigJsOperations: INumericalOperations = {
    add: (a: number, b: number): number => {
        return Big(a).plus(Big(b)).toNumber();
    },
    subtract: (a: number, b: number): number => {
        return Big(a).minus(Big(b)).toNumber();
    },
    multiply: (a: number, b: number): number => {
        return Big(a).times(Big(b)).toNumber();
    },
    divide: (a: number, b: number): number => {
        if (b === 0) throw new Error('Cannot divide by zero');
        return Big(a).div(Big(b)).toNumber();
    },
};
```

I took the code implementation from last week and asked if this is true abstraction like I intend it to be. I used Perplexity, Github Copilot, and ChatGpPT o3-mini-high. They all gave a similar response, where they confirmed it is abstraction. They all went on to talk about the benefits of abstraction, even though that wasn't in the prompt given. 

I took the same code snippet and asked about naming to each of the tools, and Github Copilot gave a similar response to what I had thought last week about the naming. 

```ts 
export interface INumericalOperations {
    add(num1: number, num2: number): number;
    subtract(num1: number, num2: number): number;
    multiply(num1: number, num2: number): number;
    divide(num1: number, num2: number): number; 
}

export const bigJsOperations: INumericalOperations = {
    add: (num1: number, num2: number): number => {
        return Big(num1).plus(Big(num2)).toNumber();
    },
    subtract: (num1: number, num2: number): number => {
        return Big(num1).minus(Big(num2)).toNumber();
    },
    multiply: (num1: number, num2: number): number => {
        return Big(num1).times(Big(num2)).toNumber();
    },
    divide: (num1: number, num2: number): number => {
        if (b === 0) throw new Error('Cannot divide by zero');
        return Big(num1).div(Big(num2)).toNumber();
    },
};
```

Perplexity started talking about what I could do to improve error handling instead of helping me with the naming like I asked. 

ChatGpt o3-mini-high gave me a bit of a curveball and said that the naming was fine, but commented about precision of using .toNumber, so it might be worth looking into that. 

I think that the hard part with AI tools is some of the ethical consideration that we have talked about before at In Time Tec, in addition to learning to use it properly. It is just like a search engine, so it is important to go to the right one based on your needs and learn to search in a way that gives you back the answers that can be beneficial. It isn't usually beneficial to put in long code blocks, but instead smaller ones that allow the model to give back precise answers to what you are looking for.

I wouldn't say any of the models gave me incorrect answers, I just think that I may have gave it too much to handle or wasn't clear enough with what I wanted. 
