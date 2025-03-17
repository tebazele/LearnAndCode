# Refactor your chosen project by improving function names and optimizing their efficiency.
# Identify areas where the function design could be clearer and more maintainable.

    I looked through our stored procedures and all of them are pretty well named.
    Most of the are getting values and then they specify what the input is in order to get
    that value back out, for example ods.spGetEntitiesByTypeID. This is a grat function name
    and the sp signifies to the front-end dev that would call this that it is actually 
    querying the database, not an internal function.

# Document your changes and the reasons behinf them in a brief report, highlighting the readability
# and maintainability

    I was able to look through some of our stored procedures and I took the time to improve
    one of them. I noticed that in a lot of our joins into temp tables we are using select *
    when we only really ever use a few columns at most. Naturalyl I changed that star into the
    column names sepereated by commas This improves both readability and efficiency because 
    not only are we only using columns that we need to, but in the select statement you can
    actually see what columns are being added to the temp table. This promotes readabiltiy
    because as someone reading the query, you might not know what columns are in the table,
    and the * only hides the column names even further. I only altered one stored procedure,
    but this is something I now know to look out for and I will continue to make those changes
    in the future.