# **Week 16: Documentation & Communication**

This README showcases examples of great vs bad documentation for the same C# feature, demonstrating the importance of clear and concise documentation for both internal use and client-facing communication. This aligns with In Time Tec's emphasis on collaboration and the Quality Manifesto's focus on customer-centric design.

## **Table of Contents**

1. **[Great Documentation](#great-documentation)**
2. **[Bad Documentation](#bad-documentation)**

## **Great Documentation**

### **Feature: Total Indemnity Calculation**

This feature sums the **`Indemnity Only Total Payments`** field of all loss reports that belong to the current reporting period. It then takes that summed value and places it in the **`Total Indemnity Amount`** field on the current reporting period. This feature does nearly identical functionality for the previous reporting period. Instead of placing the summed **`Indemnity Only Total Payments`** into the **`Total Indemnity Amount`** field as it does for the current reporting period, it will place that value into the **`Amended Total Indemnity Amount`** field on the previous reporting period. This allows for any updates that may have occurred in the previous reporting periods associated loss reports since they were first processed and is used in calculations later on in the process.

### **Requirements**

- Loss reports must have been generated for the current reporting period
- All loss reports belonging to the current reporting period must have **`Indemnity Only Total Payments`** field populated with a numeric value

### **Usage**

1. Click the **`Calculate Total Indemnity`** button displayed in the ribbon at the top of the screen.
2. A processing symbol will appear on screen with the message "Calculating Total Indemnity". 
3. The process will finish with the **`Total Indemnity Amount`** populated on the current reporting period. The previous reporting period will have the **`Amended Total Indemnity Amount`** field populated.

![image](https://github.com/In-Time-Tec/LearnAndCode/assets/137820800/33c9c086-a340-4315-8317-2f14394eb777)


### **Notes**

- The button will display once **`Create Loss Reports`** button has been clicked and loss reports have been generated for the current reporting period
- Indemnity can be calculated as often as desired, however, **`Total Indemnity Amount`** and **`Amended Total Indemnity Amount`** will be overwritten each time
- The **`Calculate Total Indemnity`** button will be displayed until assessments have been generated

## **Bad Documentation**

### **Feature: Total Indemnity Calculation**

This feature calculates indemnity.

### **How to Use**

1. Click the button in the ribbon.
2. Voila.

![image](https://github.com/In-Time-Tec/LearnAndCode/assets/137820800/30041508-ab44-4bb1-a78b-58c7a4576227)


### **Notes**

- 
