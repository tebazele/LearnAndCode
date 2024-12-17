# **Week 8: Boundaries & Integrations**

This README showcases examples of identifying and improving boundaries in a project when integrating with third-party software, focusing on creating clean interfaces between components and enhancing integrations. The purpose of this example is to demonstrate the positive impact of well-defined boundaries and integrations on software quality and continuous integration and deployment.

## **Table of Contents**

- **[Before Improving Boundaries and Integrations](#before-improving-boundaries-and-integrations)**
- **[Changes Made](#changes-made)**

## **Before Improving Boundaries and Integrations**

![image](https://github.com/In-Time-Tec/LearnAndCode/assets/137820800/2fdfcb38-d0f8-485b-a44d-44c6056078d3)

## **Changes Made**

Jeff helped me find about the only example of us using something of a third party nature in our document upload and storage functionality. The AzureHelpers.cs falls into the "adapter" territory or separating the implementation of azureblob storage and our usage and implementation. Our usage on line 41 uses the AzureHelpers which then interacts with the files in the AzureRest folder which has the implementation of the 3rd party api. So we have abstracted out and created boundaries between our way of implementing and the way the actual api implementation using our AzureHelpers.cs as the adapter role and singular location to be called from. I was not sure of how to make any changes, but wanted to at least try to demonstrate understanding of the material. 
