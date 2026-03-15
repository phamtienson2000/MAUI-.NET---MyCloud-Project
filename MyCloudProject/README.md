# ML22-23-8 Implement the SDR representation in the MAUI application with Azure Cloud Integration

This project implements the Software Engineering (SE) Project topic "ML22-23-8: Implement the SDR Representation in a MAUI Application" by integrating Microsoft Azure cloud services into a cross-platform .NET MAUI application. The application connects to Azure Queue Storage to upload files to Blob Storage, receive processing triggers, accesses Azure Blob Storage to download SDR input files (such as .txt or .csv), and renders the SDR visual output directly within the app. This integration illustrates how a MAUI-based client application can leverage Azure’s cloud capabilities to support real-time data workflows and scalable SDR visualization in a mobile or desktop environment.

## Introduction
Sparse Distributed Representation (SDR) is a foundational concept in neuroscience and machine learning, enabling efficient and noise-tolerant encoding of high-dimensional information. Visualizing SDRs is essential for interpreting their patterns and understanding their role in cognitive computation and AI systems.

This project presents a cross-platform application built with .NET MAUI that brings SDR visualization to life. Designed for both desktop and mobile environments, the app allows users to input SDR data, adjust parameters, and generate intuitive 2D visualizations. It aims to support researchers, students, and developers who want to explore SDRs in a visual and interactive way.

What sets this app apart is its seamless integration with Microsoft Azure and its support for two operating modes: Manual and Automatic. In Manual Mode, users upload SDR data files directly to Azure Blob Storage, where the app retrieves these files, processes them, and immediately displays the generated SDR images. In Automatic Mode, users send a message to Azure Queue Storage, and the app automatically retrieves the corresponding SDR file from Blob Storage, processes it, and generates multiple SDR images that are stored in the designated output container. By combining Azure Blob Storage and Queue Storage, the app provides a fully cloud-based workflow that automates file retrieval, message handling, and image output—all within a responsive and user-friendly interface.

In addition to rendering individual SDR images, the app features a CarouselView that displays all previously generated SDR images. This allows users to swipe through their results, compare visual outputs, and revisit earlier visualizations—all within a unified interface. The captured images are automatically uploaded to a dedicated Azure Blob Storage container, ensuring centralized storage and easy access across devices.

By combining MAUI’s modern UI capabilities with the scalability of Azure’s cloud infrastructure, this app provides a powerful easy-to-use platform for working with large volumes of SDR data. Users can effortlessly upload datasets, trigger processing automatically via queue messages, and manage results in the cloud—making the entire SDR visualization workflow seamless, scalable, and accessible across devices.


## Prerequisite
1. ### Local Environment setup:

To run this project, we need to install:

* [Visual Studio 2022](https://visualstudio.microsoft.com/downloads/)
* [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
* [.NET Multi-platform App UI workload](https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation?view=net-maui-8.0&tabs=vswin)

2. ### Azure Cloud Environment Setup:

* Get a Microsoft Azure Subscription
* Set up an Azure Storage account [Azure Storage Account](https://learn.microsoft.com/en-us/azure/storage/common/storage-account-create?tabs=azure-portal#create-a-storage-account). You'll need access to Azure Blob Storage and Azure Queues.
* Create a Azure Resource group [Azure Resource Group](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/manage-resource-groups-portal#create-resource-groups)
* Azure Storage Connection String: Retrieve it from the Azure Portal under your Storage Account > Access keys (in the "Security + networking" section).
* Create Blob Storage Containers: In the Azure Portal, go to the "Containers" section under your Storage Account. Create two new containers — one for uploading input files, and another for saving the SDR image files.

  
3. ### Application setup:

Before running the project, installation is made. To install and open the project, follow the following steps.

* Step 1: Clone the project into a local device for use and testing
* Step 2: git clone https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025.git
Then navigate the solution directory of the app. The solution is located on local directory/Source/MyCloudProject/MauiApp1
* Step 3: Open MauiApp1.sln with Visual Studio.
* Step 4: Build the Solution
* Step 5: Run the Application, the app will launch on your local Windows Machine.



## Overview of the Cloud Architecture
![Diagram](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/MauiCloudArchitecture.jpeg)
Figure 1: MAUI Application Architecture

The Cloud project combines the MAUI AppSDR functionalities and Azure Cloud storage ability; therefore, this section provides the Cloud Architecture to describe the combination and how the AppSDR works with the Cloud. 

The MAUI App with Cloud integration provides **two operating modes**:

1. **Manual Mode** – Users manually upload SDR files to Azure Blob Storage. The application retrieves these files, processes them, and generates SDR image outputs.  
2. **Automatic Mode** – Users send a message to Azure Queue Storage. The application automatically retrieves the corresponding SDR file from Blob Storage, processes it, and generates **multiple SDR representation images**. All output images are then stored in the designated container (`SavedBlobContainerName`).

In the following sections, we describe the **Cloud Architecture** and explain the workflow in two parts: **Manual Operation** and **Automatic Operation**.

### Method 1: Manual Mode

#### 1.	Azure Connection String:
The process begins with the user providing a connection string to access their Azure Storage Account. This connection string enables secure interaction between the application and Azure services such as Blob containers and Queues

#### 2.	Graph Configuration
Users can manually enter basic input data to generate an SDR representation

#### 3.	SDR Input File Specification
 * Users can select and upload multiple SDR files at once to store them in Azure Blob Storage
   
#### 4. Blob Storage Setup in Manual Mode
 * Users specify the container names used for organizing files:
    * 1.	Upload Container: Stores SDR files submitted for processing.
    * 2.	Download Container: Stores the results files(images) generated by the application.
 * The input data is then processed based on the chosen parameters. This processing can involve various data operations, analysis, or preparation for further tasks.
   
#### 5.	Output Page
Based on the selected input file and configured parameters, the application processes the data and generates SDR representation image.

#### 6.	Save Output File to Download Blob
Once the output is generated, the application automatically uploads it to the specified output container in Azure Blob Storage. Using the same secure connection string, the application ensures safe storage. 

### Method 2: Automatic Mode

#### 1.	Azure Connection String and Graph Configuration
User Input and Initial Connection: Users provide necessary information to the MAUI app. The Connection String in this Automatic mode is used for sending and retrieved Queue message.
 
#### 2.	Send Queue Message  
User manually send  a queue message in the Azure Queue Service. This message contains important information needed for the application to proceed with input processing. The queue message includes:
* StorageConnectionString: The Azure Connection String to connect to Container which include both Upload Blob Storage and Download Blob Storage.
* UploadBlobStorageNamerName: The name of the Azure Blob container where the SDR input file is stored (for example: .txt, .csv files).
* SavedBlobStorageName: The name of the Azure Blob container where SDR representation Images is stored after being generated by MAUI app (for example: .png files).

#### 3.	Queue Message Listener
Data Retrieval from Cloud Storage: The MAUI app retrieves the queue message from Azure Queue Service.  
This message contains the required information, including the **storage connection string**, the **name of the upload blob container** (for SDR input files), and the **name of the output blob container** (for generated SDR images).  
Using this information, the app then connects to the Azure Storage Account to perform file processing.

#### 4.	Output Page
The application processes the selected input files with the configured parameters and generates **multiple SDR visualization images** when required.  
These images are displayed in the AppSDR interface using a **Carousel View**, allowing users to swipe left or right to review them directly.

#### 5.	Save Output File Automatically to Download Blob
* All generated SDR images are automatically uploaded to the specified **Download Blob Container** (`SavedBlobContainerName`) in the Azure Storage Account. This process happens in the background and therefore requires no user interaction.
* Users can later access and download these images directly from the **SavedBlobContainerName** specified earlier in the Queue message.
 

## Azure Integration Features
1. #### Upload Files to Azure Blob Storage:

This function is triggered when the user clicks the "Upload" button. It uploads all selected local files to the specified Azure Blob Storage container. If the container does not exist, it is created automatically. Status messages are shown based on success or failure.

```csharp
 private async void OnUploadFilesClicked(object sender, EventArgs e)
 {
   
     if (string.IsNullOrEmpty(_connectionString) || string.IsNullOrEmpty(_uploadContainerName))
     {
         statusLabel.Text = "Please provide connection string and container name.";
         return;
     }

     try
     {
         BlobContainerClient containerClient = new BlobContainerClient(_connectionString, _uploadContainerName);
         await containerClient.CreateIfNotExistsAsync();

         foreach (var file in _selectedFiles)
         {
             var blobClient = containerClient.GetBlobClient(Path.GetFileName(file));
             await blobClient.UploadAsync(file, overwrite: true);
         }

         statusLabel.Text = "Files uploaded successfully.";
     }
     catch (Exception ex)
     {
         statusLabel.Text = $"Error: {ex.Message}";
     }
 }
```
2. #### Download a blob to a local file:

This function downloads a blob from Azure Blob Storage and saves it to the specified local file path. If the target directory doesn't exist, it must be created beforehand. Exceptions during download are caught and rethrown after logging.

```csharp
 private async Task DownloadBlobToFileAsync(BlobClient blobClient, string filePath)
       {
           try
           {
               BlobDownloadInfo download = await blobClient.DownloadAsync();
               using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
               {
                   await download.Content.CopyToAsync(fs);
               }
           }
           catch (Exception ex)
           {
               Console.WriteLine($"Error downloading blob to file {filePath}: {ex.Message}");
               throw;
           }
       }      
```
3. #### Process Download File

This method parses an SDR data file, opens a preview page to render the visualization, captures a screenshot of the rendered result, uploads it to Azure Blob Storage, and stores the image for later preview. The entire operation is performed on the UI thread to ensure proper rendering and navigation flow.

```csharp
private async Task ProcessDownloadedFileAsync(string filePath, ExperimentRequestMessage request)
{
    try
    {
        string fileContent = await File.ReadAllTextAsync(filePath);
        UpdateStatusLabel($"Processing file: {Path.GetFileName(filePath)}");

        int[][] activeCellsArray = ParseFileContent(fileContent);

        // Ensure the navigation to Page1 is awaited and on the main thread
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            string _saveblobstoragename = request.SavedBlobStorageName;
            var page1 = new Page1(activeCellsArray, _entryCellValues, _connectionString, _saveblobstoragename);
            await _navigation.PushModalAsync(page1);
            await Task.Delay(1000);  // 

            ImageSource screenshot = null;

            try
            {
                screenshot = await page1.SaveScreenshotToBlobStorage();
            }
            catch (Exception ex)
            {
                UpdateStatusLabel($"Error capturing screenshot: {ex.Message}");
            }
            finally
            {
              
                await _navigation.PopModalAsync();
            }

            if (screenshot != null)
            {
                CapturedImages.Add(screenshot);
            }
        });

    }
    catch (Exception ex)
    {
        UpdateStatusLabel($"Error processing file {filePath}: {ex.Message}");
    }
} 
```
4. #### Capture and upload SDR screenshot to Blob Storage

This function captures a screenshot of the GraphicsView rendering the SDR, uploads it as a .png image to the specified Azure Blob container, and returns the image as an ImageSource for immediate use in the UI (CarouselView)

```csharp
 public async Task<ImageSource> SaveScreenshotToBlobStorage()
 {
     await Task.Delay(300); // 

     var screenshotResult = await DrawableView.CaptureAsync();

     if (screenshotResult != null)
     {
         using var stream = await screenshotResult.OpenReadAsync();

         using var memoryStream = new MemoryStream();
         await stream.CopyToAsync(memoryStream);

         byte[] imageBytes = memoryStream.ToArray();

         // Upload to Azure Blob
         string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
         string blobName = $"{EntryCellValues[7]}_{timestamp}.png";

         var blobServiceClient = new BlobServiceClient(ConnectionString);
         var containerClient = blobServiceClient.GetBlobContainerClient(ContainerName);
         var blobClient = containerClient.GetBlobClient(blobName);

         using var uploadStream = new MemoryStream(imageBytes);
         await blobClient.UploadAsync(uploadStream, new BlobHttpHeaders { ContentType = "image/png" });

         // 
         var imageSource = ImageSource.FromStream(() => new MemoryStream(imageBytes));
         return imageSource;
     }
     else
     {
         return null;
     }
 }    
```
5. #### Send trigger message to Queue:

This method connects to the specified Azure Storage Queue, ensures the queue exists, and sends a cleaned-up text message. If the message is successfully sent, it clears the input field and shows a confirmation alert.

```csharp
 private async Task SendMessageToQueue(string message)
    {
        // Retrieve the connection string for use with the application.
     string connectionString = ConnectionStringEntry.Text;
     string queueName = QueueNameEntry.Text;

        // Instantiate a QueueClient which will be used to create and manipulate the queue
      QueueClient queueClient = new QueueClient(connectionString, queueName);

       try
    {
    // Create the queue if it doesn't already exist
    await queueClient.CreateIfNotExistsAsync();

    if (await queueClient.ExistsAsync())
    {
        // Send a message to the queue
        string cleanedMessage = message.Replace("\r", "").Replace("\n", "");
        await queueClient.SendMessageAsync(cleanedMessage);
        await DisplayAlert("Success", "Message sent to queue", "OK");
        MessageEditor.Text = string.Empty; // Clear the Entry after sending the message
    }
    else
    {
        await DisplayAlert("Error", "Queue does not exist", "OK");
    }
}
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to send message: {ex.Message}", "OK");
        }
}
```
6. #### Queue Message Listener

This asynchronous function continuously listens to messages from an Azure Storage Queue and processes incoming experiment requests.

```csharp

    public async Task ListenToMessagesAsync(CancellationToken cancellationToken)
    {
    QueueClient queueClient = new QueueClient(_connectionString, _queueName);

    while (!cancellationToken.IsCancellationRequested)
    {
        try
        {
            if (await queueClient.ExistsAsync())
            {
                QueueMessage[] receivedMessages = await queueClient.ReceiveMessagesAsync(maxMessages: 10, visibilityTimeout: TimeSpan.FromSeconds(30), cancellationToken: cancellationToken);

                foreach (var message in receivedMessages)
                {
                    string messageText = message.Body.ToString();

                    if (IsBase64String(messageText))
                    {
                        byte[] data = Convert.FromBase64String(messageText);
                        messageText = Encoding.UTF8.GetString(data);
                    }

                    Console.WriteLine($"Message Content: {messageText}");

                    ExperimentRequestMessage experimentRequestMessage = null;
                    try
                    {
                        experimentRequestMessage = JsonSerializer.Deserialize<ExperimentRequestMessage>(messageText);
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"JSON Deserialization Error: {ex.Message}");
                        UpdateStatusLabel($"JSON Deserialization Error: {ex.Message}");
                    }

                    if (experimentRequestMessage != null)
                    {
                        await ProcessExperimentRequestAsync(experimentRequestMessage);
                    }

                    await queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                    return;

                }
            }

            await Task.Delay(5000, cancellationToken);
        }
        catch (Exception ex)
        {
            UpdateStatusLabel($"Error receiving messages: {ex.Message}");
        }
    }
}

```
## Output Page as CarouselView
The Output Page displays generated SDR images in a swipeable CarouselView layout, allowing users to easily browse through all visualization outputs.

1. #### GalleryViewModel
The GalleryViewModel holds an ObservableCollection<ImageSource> containing the captured images. This collection is data-bound to the CarouselView, ensuring that any newly added images appear instantly without requiring manual refresh.
```csharp

public class GalleryViewModel
{
    public ObservableCollection<ImageSource> CapturedImages { get; set; }
}
```
2. #### GalleryPage
The GalleryPage constructor accepts an image collection and sets it as the BindingContext, enabling seamless binding to the UI. This structure allows the application to:

- Dynamically load and update images from the SDR processing pipeline.

- Provide a smooth, interactive browsing experience for users.

```csharp
public partial class GalleryPage : ContentPage
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GalleryPage"/> class with the specified image collection.
    /// </summary>
    /// <param name="images">The collection of <see cref="ImageSource"/> objects to display in the gallery view.</param>
    public GalleryPage(ObservableCollection<ImageSource> images)
    {
        InitializeComponent();
        BindingContext = new GalleryViewModel { CapturedImages = images };
    }
}
```

## User manual to operate the MAUI Application with Azure Cloud.
### Method 1: Manual 

#### Step 1:
- Input information for Storage Account: User need a Connection String to connect to Azure Storage Account
- Input parameters: First, we enter the graph configuration , the following is the example for the parameters. For the number type entities, try to apply the low value for Min range, and high values for Max cycles, Max range, so most Input SDR values can fit in the constraint.
Parameters
```
- Graph name: The Name of the Graph
- Max cycles: The number of Active column to be plotted
- Highlight touch: The specific Active column SDR data that should be highlighted in the graph.
- X axis title: The name of X axis
- Y axis title: The name of Y axis
- Min range of cell: The minimum value for the range of data to be plotted.
- Max range of cell: The maximum value for the range of data to be plotted.
```

![Graph Configuration](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleGraphConfig.PNG)

#### Step 2: 
Input Blobs and Saved Blob container name: next, User enter the name of Upload Blob Storage and Saved Blob Storage.
![Manual Mode](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleManualMode.PNG)

#### Step 3: 
Choose and upload files: then, User choose the input files by clicking the "Select and Upload File" button. The AppSDR will access the local device memory, pop up the choosing screen, and allow the user to choose multiple files. The file extension ".txt, .csv" is supported, so only .txt and .csv files are shown on the screen. 
![Upload File](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/Sucessful%20Upload%20Files.PNG)

- Then the files will be stored in Upload Blob Storage
![Upload Blob](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleUploadBlob.PNG)

#### Step 4: 
Generate and upload outputs: finally, the Generate and upload Output Files button is clicked. User will wait for the output generation on Carousel View. The SDR represent image will be stored in the desired Saved Blob Storage which is entered by User before.
![Output](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleSDR.PNG)
- Output images are saved in Blob Storage
![Saved Blob](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleSaveBlob.PNG)


### Method 2: Automatic Mode

#### Step 1: 
Input information for MESSAGE operation: User enter the Message Configuration editors: Connection String of Storage Account , the Queue name, and the MESSAGE content. MESSAGE has the JSON format, containing: Connection String of Storage Account , two Blobs names (Upload and Saved). User need to make sure that Sdr files to be plotted are already stored in Upload Blob Storage.
- Here is the sample Queue Message to be sent:
```
{"StorageConnectionString":"DefaultEndpointsProtocol=https;AccountName=mauisdr;AccountKey="accountkey";BlobEndpoint=https://mauisdr.blob.core.windows.net/;QueueEndpoint=https://mauisdr.queue.core.windows.net/;TableEndpoint=https://mauisdr.table.core.windows.net/;FileEndpoint=https://mauisdr.file.core.windows.net/;",
"UploadBlobStorageName": "upload","SavedBlobStorageName": "save"}
```
![First](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleAutomaticMode.PNG)

- Then Queue Message will be stored in Queue and ready to be processed.
![Step1](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleMessinQueue.PNG)

#### Step 2: 
Upload MESSAGE: after clicking Upload Message, a pop-up appears with the successful message.
![Step2](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/Samplemesssend.PNG)
#### Step 3: 
Start Listening Mode: then turn off the OK on pop-up and click on Start Listening, the app will retrieve information from the message in the queue and start processing. After clicking, User wait for SDR representation to be fully generated. 

#### Step 4: 
View the outputs: The SDR representation images will be displayed for user to view as Carousel View. In addition to the SDR images, we should check the Queue Storage content. The MESSAGE should be removed from trigger Queue. Finally, the SDR images are automatically uploaded and stored in Saved Blob Storage.
![Step4](https://github.com/UniversityOfAppliedSciencesFrankfurt/se-cloud-2024-2025/blob/TienSon/Source/MyCloudProject/Document/SampleOutputAutomatic.PNG)

## Conclusion
In conclusion, the integration of Azure Cloud Storage has significantly enhanced the capabilities of the AppSDR, enabling scalable and efficient management of both input data and visualization outputs. The newly introduced Listening Mode streamlines the user experience by automating the retrieval and rendering of SDR files. Additionally, the app supports a CarouselView, allowing users to conveniently browse through all generated SDR images in one place. Leveraging Azure’s robust cloud infrastructure, the application ensures reliable performance with large datasets, enabling fast access, secure storage, and seamless visualization.

## References
[Documentation on MAUI creation and configuration](https://learn.microsoft.com/en-us/dotnet/maui/?view=net-maui-9.0&viewFallbackFrom=net-maui-8.0)

[Example videos of building the first MAUI app](https://www.youtube.com/playlist?list=PLdo4fOcmZ0oUBAdL2NwBpDs32zwGqb9DY)

[Azure Storage](https://learn.microsoft.com/en-us/azure/storage/)
