Chapter 10- Classes

The concepts covered in the chapter are really good but the examples given are not very good.
For instance one of the examples where the author split one class into multiple classes solved the issue of breaking the class in the future when new updates are done to the class but in return he ended up with a bunch of very small classes with a single piece of functionality. If the ficus was to teach us how this approach reduces the risk of breaking a class in the future then it did a good job on that aspect.


I looked at the example code in https://github.com/In-Time-Tec/dotnet-ef-template
here I noticed classes with "manager" in the name such as EmployeeManager. After inspecting the code I did not see this class having many responsabilities other than performing operations for Employee objects. 
In this case I found no issue.

In many of the projects that I worked in the past we have used "manager" in class names to indicate that this specific class deals or operates on specifi type of objects. In this example "EmployeeManager" is a class that deals with operations affecting an Employee object. I don't doubt that classes with a "manager" in the name do in fact take many responsabilities such as a clas named "SytemManager" where a system could involve many things. My take away is that we should pay attention when using this class naming and make sure that it does not performs many responsabilities.