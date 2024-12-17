# **Week 05: Classes & Systems**

I disagree with this week's course material, to my understanding Learn and Code should be the basics and fundamentals of coding. In my opinion when you are analyzing classes and system architecture you are stepping into the realm of design and architecture which is far ahead of basic concepts. I do believe junior developers should be aware of these concepts to make fewer mistakes but the idea of refactoring existing architecture in my (very old) system is an advanced concept.

I have identified an issue in one of the classes which is very large (1000 lines) that is handling everything involving SSL Certificate utilities and below I have refactored a few areas that I believe would be more in-line with the single responsibility principle

## **Table of Contents**

- **[Example 1: Improving Class Organization](#example-1-improving-class-organization)**

## **Example 1: Improving Class Organization**

Before:

```cs
public class AlpineCertUtils
{
    public static String getAlpineBasePath(){
        "logic in place to pull in a value from the system properties that is the baseURL"
    }

    //about 10 more get methods setting endpoints and basepaths

    public static AlpineCertContact getContactFromJson(){
        "instantiates the contact object and uses a java utils library method to parse the json value to the object type"
    }

    // about 10 more methods converting json to an object type

    public static HttpSendResponse createOrganization(AlpineCertOrganization org){
        "sends a post request to the organization endpoint passing in the org object with the api key for authentication"
    }

}

```

After refactoring:

```cs
public class AlpineOrganizationUtils
{
    public static HttpSendResponse createOrganization(AlpineCertOrganization org){
        "sends a post request to the organization endpoint passing in the org object with the api key for authentication"
    }
}

public class AlpineJsonConverter
{
   public static AlpineCertContact getContactFromJson(){
        "instantiates the contact object and uses a java utils library method to parse the json value to the object type"
    }
}

public class AlpineConfig
{
    public static String getAlpineBasePath(){
        "logic in place to pull in a value from the system properties that is the baseURL"
    }
}

```

**Explanation:**

In the initial example, the **`AlpineCertUtils`** class has many responsibilities. After refactoring, I have separated a few of the responsibilities into three classes: **`AlpineOrganizationUtils`**, **`AlpineJsonConverter`**, and **`AlpineConfig`**. This refactoring follows the single responsibility principle and should improve the class' maintainability and readability.
