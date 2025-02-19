# Naming in my codebase that can be improved
   
    There are quite a few stored procedures in the database. While all of them are well named,
    there is an area that I think can be improved in a lot of them. We use a lot of temp tables to alter
    or join data in a specific way, and for example there is one stored procedure that has temp tables with
    names "StepOne", "StepTwo", etc... This is just one example of poorly named temp tables that
    could be renamed to create clarity. There is also some incorrect aliasing inside of the same procedure.

# Improved naming results

    I went through and changed the names of all temp tables, the new names are EntityWithCounty,
    EntityWithMultipleCountiesFlag, EntityWithSearchWords, and #ReturnTableWithEntitySpecificNarritive.
    I touched up the aliasing in the file as well. I think this DRASTICALLY imporved the readabilty of 
    the procedure because each new temp table has a name that specifies the purpose of that specfic step.
    I wrote the original procedure I am really glad I went back to clean this up for anyone who might need
    to alter it in the future.