# **Week 8: Boundaries & Integrations - Jeff Maughan (3rd Party Software)**

This README showcases an example of how boundaries are implemented for the only instance of third party software that I could encounter in our project, and I believe already does a good job of managing appropriate boundaries. As such, no changes are being made to the code for this submission.

## **Table of Contents**

- **[Example of boundaries with Azure Blob Storage Container](#existing-implementation-with-azure-blob-storage-container)**
- **[Changes Made](#changes-made)**
- **[Impact of Changes](#impact-of-changes)**

## **Existing Implementation with Azure Blob Storage Container**

```cs
public class SaveDocumentFileApi : PluginBase
{
    public SaveDocumentFileApi(string unsecureConfig, string secureConfig) : base(unsecureConfig, secureConfig)
    {
        RegisterApiHandler<IrisSaveDocumentFileRequest, IrisSaveDocumentFileResponse>(OnExecute);
    }

    private static void OnExecute(ICDSPluginExecutionContext executionContext, IrisSaveDocumentFileRequest request, IrisSaveDocumentFileResponse response)
    {
        _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

        string processName = $"{nameof(SaveDocumentFileApi)}.{nameof(OnExecute)}";
        executionContext.Trace($"Entered {processName}");

        _ = request ?? throw new ArgumentNullException(nameof(request));
        _ = response ?? throw new ArgumentNullException(nameof(response));

        EntityReference documentId = request.Target ?? throw new ArgumentNullException("Target is not specified.");
        string fileName = request.FileName ?? throw new ArgumentNullException("Missing Filename.");
        string fileType = request.FileType ?? throw new ArgumentNullException("Missing File Type");
        int fileSize = request.FileSize;
        string base64Content = request.Base64Content ?? throw new ArgumentNullException("Base64 File Data not supplied");
        
        string contanierName = DocumentHelpers.GetContainerNameFromDocumentType(executionContext, documentId);

        IrisAzureblobfile fileRecord = DocumentHelpers.CreateBlobFileRecord(
            executionContext,
            documentId,
            contanierName,
            fileName,
            fileSize,
            fileType);
        
        AzureHelpers.PushBlobToAzure(executionContext, fileRecord.Id, contanierName, base64Content);

        DocumentHelpers.UpdateDocumentFileCount(executionContext, documentId);

        // Attach standard (non-proxy) entity to output
        var returnEntity = new Entity(fileRecord.LogicalName, fileRecord.Id);
        returnEntity.Attributes = fileRecord.Attributes;
        response.FileRecord = returnEntity;

        executionContext.Trace($"Exiting {processName} - Completed.");
    }
}

public static class AzureHelpers
{
    public static AuthToken GetAuthToken(ICDSExecutionContext executionContext)
    {
        _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

        var processName = $"{nameof(AzureHelpers)}.{nameof(GetAuthToken)}";
        executionContext.Trace($"Entered {processName}");

        string tenantId = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.AADTenantId)
            ?? throw new Exception("Missing required Tenant Id variable");

        string clientId = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.AADClientId)
            ?? throw new Exception("Missing required Client Id variable");

        string clientSecret = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.AADClientSecret)
            ?? throw new Exception("Missing required Client Secret variable");

        string resource = "https://storage.azure.com";

        var serializer = executionContext.Container.Resolve<IJSONContractSerializer>();

        var authRequest = new GetAuthTokenRequest(serializer, tenantId, clientId, clientSecret, resource);

        using (var webRequest = executionContext.CreateWebRequest(authRequest.ApiEndpoint.ToUri()))
        {
            var authToken = authRequest.Execute(webRequest);
            executionContext.Trace($"Exiting {processName} - Completed.");
            return authToken;
        }

    }
    
    public static void PushBlobToAzure(ICDSExecutionContext executionContext, Guid blobId, string containerName, string base64Content)
    {
        _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

        string processName = $"{nameof(AzureHelpers)}.{nameof(PushBlobToAzure)}";
        executionContext.Trace($"Entered {processName}");

        _ = containerName ?? throw new ArgumentNullException(nameof(containerName));
        _ = base64Content ?? throw new ArgumentNullException(nameof(base64Content));

        string blobName = blobId.ToString();
        byte[] blob = Convert.FromBase64String(base64Content);

        string storageAccountName = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.StorageAccount)
            ?? throw new Exception("Missing required Storage Account variable");

        var authToken = GetAuthToken(executionContext);

        var azureRequest = new AzureRest.PutBlockBlobRequest(storageAccountName, containerName, blobName, blob);
        azureRequest.Sign(authToken);

        using (var webRequest = executionContext.CreateWebRequest(azureRequest.GetUri()))
        {
            azureRequest.Execute(webRequest);
        }

        executionContext.Trace($"Exiting {processName} - Completed.");
    }

    public static void PushBlobToAzure(ICDSExecutionContext executionContext, Guid blobId, string containerName, byte[] blob)
    {
        _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

        string processName = $"{nameof(AzureHelpers)}.{nameof(PushBlobToAzure)}";
        executionContext.Trace($"Entered {processName}");

        _ = containerName ?? throw new ArgumentNullException(nameof(containerName));
        _ = blob ?? throw new ArgumentNullException(nameof(blob));

        string blobName = blobId.ToString();
        
        string storageAccountName = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.StorageAccount)
            ?? throw new Exception("Missing required Storage Account variable");

        var authToken = GetAuthToken(executionContext);

        var azureRequest = new AzureRest.PutBlockBlobRequest(storageAccountName, containerName, blobName, blob);
        azureRequest.Sign(authToken);

        using (var webRequest = executionContext.CreateWebRequest(azureRequest.GetUri()))
        {
            azureRequest.Execute(webRequest);
        }

        executionContext.Trace($"Exiting {processName} - Completed.");
    }

    public static string GetAzureBlobAsBase64(ICDSExecutionContext executionContext, string containerName, Guid fileId)
    {
        _ = executionContext ?? throw new ArgumentNullException(nameof(executionContext));

        var processName = $"{nameof(AzureHelpers)}.{nameof(GetAzureBlobAsBase64)}";
        executionContext.Trace($"Entered {processName}");

        _ = containerName ?? throw new ArgumentNullException(nameof(containerName));

        string storageAccountName = executionContext.Settings.GetValue<string>(PluginSettings.VariableKeys.StorageAccount)
            ?? throw new Exception("Missing required Storage Account variable");

        var authToken = GetAuthToken(executionContext);

        var azureGetRequest = new AzureRest.GetBlockBlobRequest(storageAccountName, containerName, fileId.ToString());
        azureGetRequest.Sign(authToken);

        using (var webRequest = executionContext.CreateWebRequest(azureGetRequest.GetUri()))
        {
            var azureGetResponse = azureGetRequest.Execute(webRequest) as AzureRest.GetBlockBlobResponse;
            byte[] blob = azureGetResponse.Blob;
            string base64String = Convert.ToBase64String(blob);

            executionContext.Trace($"Exiting {processName} - Completed.");
            return base64String;
        }
    }
}
```

## **Changes Made**

- None

## **Impact of Changes**

I believe there are no appropriate changes to be made in this current implementation as the third party functionality is already wrapped in a helper class, such that the boundaries/integration with Azure Blob Storage is managed in a single place and the implementation can be managed through this intermediary layer.
