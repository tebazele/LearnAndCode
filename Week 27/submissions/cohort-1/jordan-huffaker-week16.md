# **Week 16: Documentation & Communication**

## **Table of Contents**

1. **[Create a protocol through the application](#create-a-protocol-through-the-application)**
2. **[Create a protocol through an API call](#create-a-protocol-through-an-api-call)**
3. **[Notes](#notes)**

## **Feature: Adding a Treatment Protocol**

This feature allows the user to create a new treatment protocol for a specific diagnosis. The user will be able to add any medicines to the protocol that are in the "Treatment" category.

### **Create a protocol through the Application**

1. Navigate to the "Health" section in the sidebar.
2. Click on the "Health Protocols" tab.
3. Click on the "Add Treatment Protocol" button.
4. In the "Diagnosis" dropdown, select a diagnosis or create a new one.
5. Provide a name for the protocol in the "Treatment Protocol Name" field.
6. In the "Medicines" table, select all of the medicines that you would like to add to the protocol.
7. Click the "Save" button.

### **Create a protocol through an API call**

1. Send a POST request to the following endpoint: **`/api/{feedLotId}/TreatmentProtocol`**
   - **`feedLotId`**: The ID of the feedlot to which the protocol will be assigned.
2. Include the following parameters in the request body:
   - **`diagnosisId`**: The ID of the diagnosis to which the protocol will be assigned.
   - **`name`**: The name of the protocol.
   - **`medicalItemIds`**: An array of medical items' IDs to be added to the protocol.

### **Notes**

- If the corresponding feedlot already has a treatment using this name, the protocol will not be created. The user will need to reattempt the request with a different name.
