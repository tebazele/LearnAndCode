# **Week 4: Code Review - Quinnton Perri**

## **Table of Contents**

- **[Before Code Review](#before-code-review)**
- **[Feedback from Code Review](#feedback-from-code-review)**
- **[After Implementing Feedback](#after-implementing-feedback)**
- **[Code Review Impact](#code-review-impact)**

## **Before Code Review**

```cs
// Sample code before code review
import { useCallback, useEffect, useRef, useState } from 'react';
import { convertDateToNumber } from '../../helpers/CommonFunc';
import { IAuth } from '../Interface/AuthInterface';
import Auth from '../../Auth/Auth';

const IdleUserHook = () => {
    const [auth] = useState<IAuth>(Auth());

    const idleMaxTimeout = 28800000; //NOTE This is 8 hours in milliseconds for logout inactivity => 28800000 * 2 = 57600000 (used as test for next day)
    const todayRef = useRef<Date>(new Date());
    const dateTimeExpirationRef = useRef<Date>(); //NOTE These properties are globally defined for scope access issues in useEffect and logout usage.
    const intervalRef = useRef<NodeJS.Timer>();

    //NOTE this function is ran whenever a listener notices when user is no longer idle
    const updateTimeExpires = useCallback(() => {
        todayRef.current = new Date();
        const expirationDateTime = new Date(todayRef.current);
        expirationDateTime.setMilliseconds(
            todayRef.current.getMilliseconds() + idleMaxTimeout,
        );
        return (dateTimeExpirationRef.current = expirationDateTime);
    }, []);

    const removeListeners = useCallback(() => {
        window.removeEventListener('click', updateTimeExpires);
        window.removeEventListener('mousemove', updateTimeExpires);
        window.removeEventListener('scroll', updateTimeExpires);
        window.removeEventListener('keypress', updateTimeExpires);
        clearInterval(intervalRef.current);
    }, [updateTimeExpires]);

    const checkForInactivity = useCallback(() => {
        //NOTE since global state is setting time expiration as undefined, we need to set it for no automatic logout
        if (dateTimeExpirationRef.current === undefined) {
            updateTimeExpires();
        }
        todayRef.current = new Date();

        if (
            convertDateToNumber(dateTimeExpirationRef.current || new Date()) <
            convertDateToNumber(todayRef.current)
        ) {
            removeListeners();
            auth.logout();
        }
    }, [auth, removeListeners, updateTimeExpires]);

    //NOTE this useEffect sets the listeners to update the expiration time and assigning the interval on a global level allowing cancelation.
    useEffect(() => {
        const interval = setInterval(() => {
            checkForInactivity();
        }, 60000);

        intervalRef.current = interval;

        updateTimeExpires();

        window.addEventListener('click', updateTimeExpires);
        window.addEventListener('mousemove', updateTimeExpires);
        window.addEventListener('scroll', updateTimeExpires);
        window.addEventListener('keypress', updateTimeExpires);
        return () => {
            removeListeners();
        };
    }, [checkForInactivity, updateTimeExpires, removeListeners]);
    return <></>;
};

export default IdleUserHook;


```

## **Feedback from Code Review**

1. This is an Anti-Pattern, we are trying to create an react hook. Though this is an component returning blank jsx element.
2. There is allot of variables keeping track of different times, and I don't think we neccisarily need them all.
3. What about this running after the user is logged out since the login page is also a part of our application.
4. Considering you are using milliseconds to manage number of hours, why not use strictly hours for this?
5. This causes the state to update over 200+/min whenever a user is active, so we should find a way to limit the number of times this state updates as a users active.

## **After Implementing Feedback**

```cs
// Sample code after implementing feedback from code review
import { useCallback, useEffect, useState } from 'react';

const idleMaxTimeoutInHours = 8;
const timeToWaitToCheckForActivityInSeconds = 60;
const timeToWaitToCheckForExpirationInSeconds = 60 * 10;

const useIdleUserLogout = (
    logout: () => void,
    isAuthenticated: () => boolean,
) => {
    const [lastActiveTime, setLastActiveTime] = useState<Date>(new Date());

    const handleUserActive = useCallback(() => {
        setLastActiveTime(new Date());
    }, []);

    useEffect(() => {
        const timeout = setTimeout(() => {
            window.addEventListener('click', handleUserActive);
            window.addEventListener('mousemove', handleUserActive);
            window.addEventListener('scroll', handleUserActive);
            window.addEventListener('keypress', handleUserActive);
        }, timeToWaitToCheckForActivityInSeconds * 1000);

        return () => {
            window.removeEventListener('click', handleUserActive);
            window.removeEventListener('mousemove', handleUserActive);
            window.removeEventListener('scroll', handleUserActive);
            window.removeEventListener('keypress', handleUserActive);
            clearTimeout(timeout);
        };
    }, [handleUserActive, lastActiveTime]);

    useEffect(() => {
        const interval = setInterval(() => {
            const expirationDateTime = new Date(lastActiveTime);
            expirationDateTime.setHours(
                expirationDateTime.getHours() + idleMaxTimeoutInHours,
            );
            if (expirationDateTime < new Date() && isAuthenticated()) {
                logout();
            }
        }, timeToWaitToCheckForExpirationInSeconds * 1000);

        return () => {
            clearInterval(interval);
        };
    }, [isAuthenticated, lastActiveTime, logout]);
};

export default useIdleUserLogout;


```

## **Code Review Impact**

The code review process and the subsequent implementation of feedback have led to the following improvements in the code:

1. The **`updateTimeExpires()`** method has been renamed to **`handleUserActive()`** since the listener triggers handling user activity.
2. Variables **`todayRef`** and **`intervalRef`** have been removed and replaced with **`lastActiveTime`** to limit the amount of used variables.
3. The logic for logging users out has been improvised to not logout users on the login page. The imported **`isAuthenticated()`**, makes it so it won't refresh the user on login.
4. The UseEffects now returns to close all listeners whenever **`lastActiveTime`** updates. Than continues the UseEffect on a timeout to set up listeners and interval again to limit state updates.
5. **`idleMaxTimeoutInHours`** is now implemented so we don't need to save **`dateTimeExpirationRef`** like we have. We just add the hours to the **`lastActiveTime`** to dictate this.

These changes have made the code more readable, maintainable, and adherent to best practices, showcasing the importance of code review in ensuring high-quality software.
