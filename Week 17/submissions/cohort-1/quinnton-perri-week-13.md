# **Week 13: Concurrency & Performance**

This weeks reading has helped me acknowledge we already have allot of co-currentcy in our code. In order for us to handle lots of data in a giving time, we break things out into BGJobs and divi up the work. We also have a column in place on our entities to keep track upon updating to see if it changes before this update, so changes aren't overwritten from previous update, and we re-sceduale this update task to try again with the updated code unlike last time so we are 100% accurate in our continuous commodidty amount changes and record updates.

I wasn't able to see sections that could use better Co-Currency throughout my project. So I'll go over some portions I worked on that I related too while reading this chatper.

## **Table of Contents**

- **[Example 1: Using Producer Comsumer for Performance Improvement](#example-1-using-producer-comsumer-for-performance-improvement)**
- **[Example 2: Handling Readers Writers](#example-2-handling-readers-writers)**
- **[Example 3: Caching for Performance Optimization](#example-3-caching-for-performance-optimization)**

## **Example 1: Using Producer-Comsumer for Performance Improvement**

Before:

```cs
    List<int> invoiceIds = availableInvoices.Select(invoice => invoice.InvoiceId).ToList();

    if (invoiceIds.Count > 0)
    {
        foreach (var id in invoiceIds)
        {
            using var jc = new BackgroundJobContext(_requestContext.TenantId, _requestContext.FeedLotId);
            BackgroundJob.Schedule<InvoiceService>(invoiceService => invoiceService.CreateBillingInvoiceBGJob(id), TimeSpan.Zero);
        }
    }

```

After refactoring:

```cs
    List<int> invoiceIds = availableInvoices.Select(invoice => invoice.InvoiceId).ToList();
    List<List<int>> bundleInvoice = ListHelper.ChunkBy(invoiceIds);

    if (bundleInvoice.Count > 0)
    {
        foreach (var bundle in bundleInvoice)
        {
            if (bundle.Count > 0)
            {
                using var jc = new BackgroundJobContext(_requestContext.TenantId, _requestContext.FeedLotId);
                BackgroundJob.Schedule<InvoiceService>(invoiceService => invoiceService.CreateBillingInvoiceBGJob(bundle), TimeSpan.Zero);
            }
        }
    }

```

**Explanation:**

We used to have a BGJob scedualed for each invoice we needed to be generated. This worked in the meantime, though we ran into some issues regarding the 'Dining Philosophers' metaphor like mentioned in this weeks chapter.
Each BGJob run calls PDFGenerator to get a PDF. Though PDFGen ran out of rescources to generate 20+ invoices at a time. By changing the BGJob to take a bundle of invoiceIds instead of an Single Invoice. We are able to successfully manage the resources for PdfGen knowing < 13 invoices will be generated w/ PdfGen at one time. This can be shortened more by increasing the Bundle Count/Length, though require the BGJob to have more time proccessing additional records.

## **Example 2: Handling Readers Writers**

Before:

```cs
private async Task HandleFeedlotDateFilter(Stream response, Stream blobFile, DateTime filterDate){}...
    using (StreamWriter streamWriter = new StreamWriter(response))
    {
        using (var fileReader = new StreamReader(blobFile))
        {
            while (fileReader.Peek() >= 0)
            {
                var line = fileReader.ReadLine();
                var split = line.Split(',');
                var feedlotNameRow = split[4];
                var date = split[5].Split('-');

                if (feedlotNameRow == header)
                {
                    await streamWriter.WriteLineAsync(line);
                }
                else if (feedlotNameRow == feedlotName)
                {
                    int year;
                    int month;
                    int day;
                    if (date.Length < 3)
                    {
                        throw new ApiException(ErrorResponse.ErrorEnum.FileContentType);
                    }
                    var canparse = int.TryParse(date[0], out year);
                    //This isn't used anymore so I'm not sure if the turnary here actually works. Added this change
                    // Beforehand just ( canparse = int.TryParse(date[1], out month) ) && ( canparse = int.TryParse(date[2], out day) )
                    canparse.GetType() == int ? canparse = int.TryParse(date[1], out month) : null;
                    canparse.GetType() == int ? canparse = int.TryParse(date[2], out day) : null;
                    if (canparse && new DateTime(year, month, day) >= filterDate)
                    {
                        await streamWriter.WriteLineAsync(line);
                    }
                }
            }
        }
        response.Position = 0;
    }

```

After refactoring:

```cs
        private FileStreamResult WriteCsvResult<T>(IEnumerable<T> relevantRecords, ReportTypeEnum reportType, FileTypeEnum fileType, Stream resultStream)
        {
            try
            {
                using (StreamWriter resultStreamWriter = new StreamWriter(resultStream))
                {
                    using (CsvWriter csvWriter = new(resultStreamWriter, CultureInfo.InvariantCulture))
                    {
                        csvWriter.WriteRecords(relevantRecords);
                    }
                }

                var provider = new FileExtensionContentTypeProvider();
                provider.GetContentType($"{reportType.ReportTypeGetEnumString()}.{fileType.FileTypeGetEnumString()}", out string contentType);

                return new FileStreamResult(resultStream, contentType);
            }
            catch (Exception ex)
            {
                var paramsDict = new Dictionary<string, string>()
                {
                    {nameof(relevantRecords), relevantRecords.Count() > 0  ? JsonSerializer.Serialize(relevantRecords) : "" },
                    {nameof(reportType), reportType.ToString() },
                    {nameof(fileType), fileType.ToString() },
                    {nameof(resultStream), resultStream != null ? JsonSerializer.Serialize(resultStream) : "" },
                };
                _logger.LogErrorExt(ex, nameof(WriteCsvResult), paramsDict, ex.Message);
                throw;
            }
        }

```

**Explanation:**

This Code portion was, having Databricks create DataFrame Tables for display in PowerBi. Also having Databricks create these DataTables and Excel files for available Download.
I ran into some issue when trying to create new streams and reading the data I would like to write, and getting errors regarding cannot access closed streams.

In the first example I'm just Writing to the response after reading through csv generated/downloaded from Databricks/Blobstorage. Though this didn't resolve the issue I was looking into. I couldn't set it it up to make it dynamic for all reports we are writing csv => csv for.

After I was able to change the way I was writing and Handling the Hospital Report Data, I was able to convert the unique HandleHospitalReport data function (Since it wrote the csv Response). I added an additional step to the Back-end process. So we return **List<T> relevantRecords** from **(Task) HandleFeedlotDateFilter**, than we pass this to the dynamic **(FileStreamResult) WriteCsvResult** which converts the list to **IEnumerable<T>** This <T> ModelObject needs to have [Name: Property_Name_of_column] for each property.
Using **CsvWriter** really helped with handling the Data. I no longer need to filter report data line by line and write them accourdingly.

This has helped with being able to create a guideline/onePager for how others can follow my footsteps in re-creating and getting Databricks Generated reports from blob storage.

## **Example 3: Caching for Performance Optimization**

Before:

```cs
    public async Task<InvoicePDFRequestModel> GetLotsPDFData(int lotId, DateTime startDate, DateTime endDate, bool isPreview)
    {
        InvoiceModel invoiceModel = new()
        {
            BillingStartDate = startDate,
            BillingEndDate = endDate,
            LotId = lotId,
            FeedlotId = (int)_requestContext.FeedLotId,
            IsPreview = isPreview,
        };
        Invoice invoice = _mapper.Map<InvoiceModel, Invoice>(invoiceModel);
        InvoicePDFRequestModel PdfData = await GetInvoicePDFData(invoice);
        return PdfData;
    }

```

After refactoring:

```cs
        public async Task<InvoicePDFRequestModel> GetLotsPDFData(int lotId, DateTime startDate, DateTime endDate, bool isPreview)
        {
            var invoices = _invoiceRepo.GetListOfInvoice(lotid, startDate, endDate, IsPreview, Sort: 'BillingStartDate Desc');
            Invoice invoice = new();
            InvoicePDFRequestModel PDFData = null;
            if(invoices.count > 0){
                invoice = invoices.FirstorDefault();
                PDFData = invoice.GetChache();
            }
            if(PDFData == null){
                InvoiceModel invoiceModel = new()
                {
                    BillingStartDate = startDate,
                    BillingEndDate = endDate,
                    LotId = lotId,
                    FeedlotId = (int)_requestContext.FeedLotId,
                    IsPreview = isPreview,
                };
                invoice = _mapper.Map<InvoiceModel, Invoice>(invoiceModel);
                InvoicePDFRequestModel PdfData = await GetInvoicePDFData(invoice);
            }
            return PdfData;
        }

```

**Explanation:**

In the first example we didn't have any cacheing for Invoice Entity. So we have this function that goes over ALL the charges and records created fopr a lot to return it's displayed PDfData.
After adding the Cache Property to the entity, since this is update upon PDFGeneration for said Invoice. We are able to grab the most recent invoice instead and return that instead of going though all the data to re-calculate this information. Though if this data doesn't exist than continue with previous implementation.
(This works for Current Billing Periods in Feedlot Manager for we don't allow to generate the current period. So we'll send the current billing period StartDate and EndDate, and we'll get the invoice data needed since we aren't through with the current-billing period)
Figuring today is '11/2/2023' the Current Billing Date range if Bi-weekly billing would be 11/1/2023 (startDate) and 11/15/2023 (endDate) and create an invoice Model to show a preview of what this invoice would look like w/o generating. Though if generated return that instead.
