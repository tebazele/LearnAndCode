# **Week 3: Functions - Refactoring Example**

This README showcases an example of refactoring code with a focus on improving function names and structure. The purpose of this example is to demonstrate the positive impact of well-named and well-structured functions on code readability and maintainability.

## **Table of Contents**

- **[Before Refactoring](#before-refactoring)**
- **[After Refactoring](#after-refactoring)**
- **[Refactoring Explanation](#refactoring-explanation)**

## **Before Refactoring**

```cs
// Sample code with poor function names and structure

//I wanted to preface this function that me and one other on the team believe it works fine and doesn't need refactoring, while somebody else believes it doesn't follow the single responsibility principle and needs refactored I think this would be a good learning experience and discussion topic.

//this function is doing 2 things, it is validating the header exists and is in the right format. It is also reassigning the header variable and parsing from string to UUID type. The conflict between the engineering team is that this function is doing 2 things but one of them is a one liner, do we abstract this helper method out further with this one liner or do we leave it as is? both of these helper methods would then be in the 3rd layer of abstraction.

public class ApiKeyAuthenticationFilter {

    private UUID getHeaderUuid (HttpServletRequest request, String header) throws AuthenticationException {
       String name = request.getHeader(header);
       UUID headerUuid;

       if(StringUtils.isEmpty(name)){
        throw new AuthenticationException("Header cannot be empty"){};
       }
       try {
        headerUuid = UUID.fromString(name);
           } catch (IllegalArgumentException e){
                 throw new AuthenticationException("is not a valid UUID"){};
            }
    return headerUuid;
    }

}

```

## **After Refactoring**

```cs
// Refactored code with abstract function


public class ApiKeyAuthenticationFilter {

    private void validateHeaderUuid (HttpServletRequest request, String header) throws AuthenticationException {
       String name = request.getHeader(header);
       if(StringUtils.isEmpty(name)){
        throw new AuthenticationException("Header cannot be empty"){};
       } else if (!(name.matches("someUUID"))){
            throw new AuthenticationException("is not a valid UUID"){};
       }
    }

    private UUID getHeaderUuid(HTTpServeletRequest request, String header){
        String name = request.getHeader(header);
        try{
            headerUuid = UUID.fromString(name);
        } catch (IllegalArgumentException e){
            throw new AuthenticationException("is not a valid UUID"){};
        }
        return headerUuid;
    }
}

// both of these methods would then be called in the 2nd abstract function
```
