# Code To Be Reviewed

File Name: wp-content/plugins/dfm-document-management-system/includes/models/dfm-table-constructor.php

Code:
```
        if($wpdb->last_error) {
            echo 'Error: ' . $wpdb->last_error;
        } else {
            //echo '1';//echoing output here is not advised.
        }
```

Feedback: "please remove else condition if it not required."

Result: Removed code entirely.

# Reflection

While a simple example, I had a lot of code in my feature that were there for me, not the product, so my review addressed that where I removed it. If I have code that is unnecessary it shouldn't be in there in the first place. It functions like a ```console.log()``` but the effect this has on the program actually matters. Firstly, console.logging certain information is viewable to the user which isn't professional but also may show information we don't want to display. While I haven't done this, I have seem some people put inappropriate console messages while debugging and if that goes to production (or seen in a demo) that would be a very negative mark on the professionalism of the organization. So, that is why I decided to remove the live echo. What happens on the front-end with this code is attempt to display the information, but WordPress will actually flag it and give a warning banner. This runs when a plug-in is installed, so while it would only be seen by the person installing it, if that person is a partner/end-user, then the entire system seems to be questionable. Then, of course, I removed the commented out code because it has no actual benefit.

Since I am new to code reviews, it was very helpful to have someone point out, not necessarily bad code, but code that I think is non-consequential actually has an effect.