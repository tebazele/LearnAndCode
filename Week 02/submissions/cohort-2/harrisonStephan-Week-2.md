There are lots of areas where naming can be addressed in my code base. The examples that I can think of have been created by me, as I have been working on learning better naming. 

The example that I can think of is here in this code base: 

```ts
export interface INumericalOperations {
    add(a: number, b: number): number;
    subtract(a: number, b: number): number;
    multiply(a: number, b: number): number;
    divide(a: number, b: number): number; 
}
```

This is an interface that is used for our numerical operations library BigJs. Naming is hard for me, so I am uncertain as to if I am doing the right thing or naming it correctly. 

This code be refactored into something like this: 

```ts
export interface INumericalLibraryOperations {
    add(numberOne: number, numberTwo: number): number;
    subtract(numberOne:: number, numberTwo: number): number;
    multiply(numberOne:: number, numberTwo: number): number;
    divide(numberOne:: number, numberTwo: number): number; 
}
```

I think this works, but part of me feels like this could be taking it too far. I like changing it to INumericalLibraryOperations, but I think a and b would have been fine. 

This doesn't have a major impact as this is only a small portion of the application and not used in many places yet. I think that the benefit of this is that it would be setup to be understood more quickly the interface purpose. 

It doesn't have a great impact as mentioned before, but I think as I am more aware of naming during the process of cleaning our code base our naming can and will just get better over time. 
