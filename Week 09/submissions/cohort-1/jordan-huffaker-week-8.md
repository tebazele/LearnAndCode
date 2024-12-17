# **Week 8: Boundaries & Integrations**

## **Table of Contents**

- **[Before Improving Boundaries and Integrations](#before-improving-boundaries-and-integrations)**
- **[After Improving Boundaries and Integrations](#after-improving-boundaries-and-integrations)**
- **[Changes Made](#changes-made)**
- **[Impact of Changes](#impact-of-changes)**

## **Before Improving Boundaries and Integrations**

```cs
export const apiCall = async (
    .
    .
    .
    showBackendErrorToast = false,
) => {
    try {
        .
        .
        .
    } catch (error) {
        return handleError(error, showBackendErrorToast);
    }
};

export const handleError = (
    //eslint-disable-next-line @typescript-eslint/no-explicit-any
    { response }: any,
    showBackendErrorToast: boolean,
) => {
    if (showBackendErrorToast && response?.data?.title) {
        genericToastError(response.data.title);
    }
    const status = isNaN(+response?.data?.type)
        ? response?.status
        : response?.data?.type;
    return { status };
};

```

## **After Improving Boundaries and Integrations**

```cs
export interface AxiosDataResponse {
    status: number;
    title: string;
    traceId: string;
    type: string;
}

export const apiCall = async (
    .
    .
    .
    showBackendErrorToast = false,
) => {
    try {
        .
        .
        .
    } catch (error) {
        if (Axios.isAxiosError(error)) {
            return handleError(error, showBackendErrorToast);
        } else {
            return HttpStatusCode.BadRequest;
        }
    }
};

export const handleError = (
    { response }: AxiosError<AxiosDataResponse>,
    showBackendErrorToast: boolean,
) => {
    if (showBackendErrorToast && response?.data?.title) {
        genericToastError(response.data.title);
    }
    const status = isNaN(+response?.data?.type)
        ? response?.status
        : response?.data?.type;
    return { status };
};
```

## **Changes Made**

- Created an interface for the Axios response data.
- Added the AxiosError<AxiosDataResponse> to the handleError function.
- Added a check to the apiCall function to confirm that the error is an Axios error.
- Handle case where the error is not an Axios error (this will currently never happen in the app).

## **Impact of Changes**

In my opinion, the third-party softwares being used already have clearly defined boundaries set. The only thing that I could think of that would be beneficial to do would be to create an interface for the Axios response data. Instead of assuming the type of the data being retrieved of AxiosErrors, we have a clearly defined interface that we can refer to instead. this is one less hurdle that other developers will have to worry about when working with the code.

I think that there are still some additional changes that need to be made. For example, since TypeScript prevents us from defining the type of the error, we have to confirm that the error is an Axios error before we can use the AxiosError interface. I think that there is probably a better way to handle this, but am not yet sure what that would be.
