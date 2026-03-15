
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Azure.Core;
using Microsoft.Maui.Controls;
using System;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace MauiApp1
{
    /// <summary>
    /// Handles listening to Azure Queue messages, downloading SDR-related blob files from Azure Blob Storage,
    /// processing their content, and generating corresponding image views in the UI.
    /// </summary>
    public class QueueMessageListener
    {
        private readonly string _connectionString;
        private readonly string _containerName;
        private readonly string _queueName;
        private readonly Label _statusLabel;
        private readonly INavigation _navigation;
        private readonly string[] _entryCellValues;

        /// <summary>
        /// Gets the collection of captured image screenshots generated during file processing.
        /// </summary>
        public ObservableCollection<ImageSource> CapturedImages { get; } = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="QueueMessageListener"/> class with required dependencies.
        /// </summary>
        /// <param name="connectionString">The Azure Storage connection string.</param>
        /// <param name="queueName">The name of the Azure Queue to listen to.</param>
        /// <param name="containerName">The name of the Blob container used in manual mode.</param>
        /// <param name="statusLabel">The status label UI element for displaying updates.</param>
        /// <param name="navigation">The navigation service used for pushing/popping pages.</param>
        /// <param name="entryCellValues">The configuration values for rendering SDR data.</param>
        public QueueMessageListener(string connectionString, string queueName, string containerName, Label statusLabel, INavigation navigation, string[] entryCellValues)
        {
            _connectionString = connectionString;
            _queueName = queueName;
            _statusLabel = statusLabel;
            _navigation = navigation;
            _containerName = containerName;
            _entryCellValues = entryCellValues;   
        }

        /// <summary>
        /// Starts listening to Azure Queue messages and processes them if available.
        /// Automatically deserializes message content and processes blob files as needed.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel the background listening loop.</param>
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
        /// <summary>
        /// Checks whether a string is a valid Base64-encoded string.
        /// </summary>
        /// <param name="base64">The string to validate.</param>
        /// <returns><c>true</c> if the string is a valid Base64 format; otherwise, <c>false</c>.</returns>
        private bool IsBase64String(string base64)
        {
            Span<byte> buffer = new Span<byte>(new byte[base64.Length]);
            return Convert.TryFromBase64String(base64, buffer, out _);
        }

        /// <summary>
        /// Handles the deserialized experiment request and processes all related blob files.
        /// Captures screenshots after rendering each file visually.
        /// </summary>
        /// <param name="request">The deserialized experiment request containing storage info.</param>
        private async Task ProcessExperimentRequestAsync(ExperimentRequestMessage request)
        {
            try
            {
                //CapturedImages.Clear(); // Reset list before processing

                UpdateStatusLabel($"Processing experiment request: {request.UploadBlobStorageName}");

                var blobServiceClient = new BlobServiceClient(request.StorageConnectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient(request.UploadBlobStorageName);

                if (!await containerClient.ExistsAsync())
                {
                    UpdateStatusLabel("Container does not exist.");
                    return;
                }

                //  Get all .txt files first
                var txtFiles = new List<BlobItem>();
                await foreach (var blobItem in containerClient.GetBlobsAsync())
                {
                    if (blobItem.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||blobItem.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                        txtFiles.Add(blobItem);
                }

                if (txtFiles.Count == 0)
                {
                    UpdateStatusLabel("No .txt files found in container.");
                    await MainThread.InvokeOnMainThreadAsync(() =>
                        Application.Current.MainPage.DisplayAlert("Notice", "No data files found.", "OK"));
                    return;
                }

                //  Process each file
                foreach (var blobItem in txtFiles)
                {
                    try
                    {
                        var blobClient = containerClient.GetBlobClient(blobItem.Name);
                        var localFilePath = Path.Combine(Path.GetTempPath(), SanitizeFileName(blobItem.Name));

                        if (!Directory.Exists(Path.GetDirectoryName(localFilePath)))
                            Directory.CreateDirectory(Path.GetDirectoryName(localFilePath));

                        await DownloadBlobToFileAsync(blobClient, localFilePath);
                        UpdateStatusLabel($"Downloaded file: {blobItem.Name}");

                        await ProcessDownloadedFileAsync(localFilePath,request);
                    }
                    catch (Exception ex)
                    {
                        UpdateStatusLabel($"Error with file '{blobItem.Name}': {ex.Message}");
                    }
                }

                //  Show GalleryPage after all images are ready
                if (CapturedImages.Count > 0)
                {
                    await Task.Delay(500);
                    await MainThread.InvokeOnMainThreadAsync(() =>
                        _navigation.PushAsync(new GalleryPage(CapturedImages)));
                }
                else
                {
                    await MainThread.InvokeOnMainThreadAsync(() =>
                        Application.Current.MainPage.DisplayAlert("Notice", "No images were captured.", "OK"));
                }
            }
            catch (Exception ex)
            {
                UpdateStatusLabel($"Critical error: {ex.Message}");
            }
        }
        /// <summary>
        /// Downloads a blob to a local file path.
        /// </summary>
        /// <param name="blobClient">The blob client representing the file.</param>
        /// <param name="filePath">The local path to save the blob content.</param>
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

        /// <summary>
        /// Replaces invalid filename characters in a blob name with underscores.
        /// </summary>
        /// <param name="fileName">The original blob filename.</param>
        /// <returns>A sanitized, filesystem-safe filename.</returns>
        private string SanitizeFileName(string fileName)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName;
        }

        /// <summary>
        /// Processes a downloaded SDR file and pushes <see cref="Page1"/> modally to render and capture a screenshot.
        /// </summary>
        /// <param name="filePath">The path to the downloaded SDR file.</param>
        /// <param name="request">The request message containing configuration details.</param>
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

        /// <summary>
        /// Processes a downloaded SDR file in manual mode (i.e., without a queue message).
        /// </summary>
        /// <param name="filePath">The path to the downloaded file.</param>
        private async Task ProcessDownloadedFileManualAsync(string filePath)
        {
            try
            {
                string fileContent = await File.ReadAllTextAsync(filePath);
                UpdateStatusLabel($"Processing file: {Path.GetFileName(filePath)}");

                int[][] activeCellsArray = ParseFileContent(fileContent);

                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    var page1 = new Page1(
                        activeCellsArray,
                        _entryCellValues,
                        _connectionString, // dùng trực tiếp containerName từ Manual input
                        _containerName
                    );

                    await _navigation.PushModalAsync(page1);
                    await Task.Delay(1000); // để OnAppearing() có thời gian xử lý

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

         ///<summary>
        /// Parses the content of an SDR `.txt` or `.csv` file and converts it into a 2D int array for rendering.
        /// </summary>
        /// <param name="fileContent">The full file content as a raw string.</param>
        /// <returns>A 2D integer array representing active SDR cell values per column.</returns>
        private int[][] ParseFileContent(string fileContent)
        {
            string[] lines = fileContent.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            List<int[]> activeCellsColumn = new List<int[]>();

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] numbers = line.Split(',', StringSplitOptions.RemoveEmptyEntries);
                List<int> parsedNumbers = new List<int>();
                bool hasNonZeroValue = false;

                foreach (string numberString in numbers)
                {
                    string trimmedNumberString = numberString.Trim();
                    if (string.IsNullOrEmpty(trimmedNumberString))
                    {
                        continue;
                    }

                    if (int.TryParse(trimmedNumberString, out int parsedNumber))
                    {
                        if (parsedNumbers.Count == 0 && parsedNumber == 0)
                        {
                            hasNonZeroValue = false;
                            break;
                        }

                        parsedNumbers.Add(parsedNumber);

                        if (!hasNonZeroValue && parsedNumber != 0)
                        {
                            hasNonZeroValue = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error parsing line: '{line}'. Value: '{trimmedNumberString}' is not a valid number.");
                    }
                }

                if (hasNonZeroValue)
                {
                    activeCellsColumn.Add(parsedNumbers.ToArray());
                }
            }

            return activeCellsColumn.ToArray();
        }

        /// <summary>
        /// Updates the UI status label with the specified message on the main thread.
        /// </summary>
        /// <param name="message">The status text to display.</param>
        private void UpdateStatusLabel(string message)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _statusLabel.Text = $"Status: {message}";
            });
        }

        public async Task ProcessAllFilesInContainerAsync(string UploadcontainerName, string storageConnectionString)
        {
            UpdateStatusLabel($"Processing container: {UploadcontainerName}");

            var blobServiceClient = new BlobServiceClient(storageConnectionString);
            var containerClient = blobServiceClient.GetBlobContainerClient(UploadcontainerName);

            if (!await containerClient.ExistsAsync())
            {
                UpdateStatusLabel("Container does not exist.");
                return;
            }

            var txtFiles = new List<BlobItem>();
            await foreach (var blobItem in containerClient.GetBlobsAsync())
            {
                if (blobItem.Name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                    blobItem.Name.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
                {
                    txtFiles.Add(blobItem);
                }
            }

            if (txtFiles.Count == 0)
            {
                UpdateStatusLabel("No .txt or .csv files found in container.");
                await MainThread.InvokeOnMainThreadAsync(() =>
                    Application.Current.MainPage.DisplayAlert("Notice", "No data files found.", "OK"));
                return;
            }

            foreach (var blobItem in txtFiles)
            {
                try
                {
                    var blobClient = containerClient.GetBlobClient(blobItem.Name);
                    var localFilePath = Path.Combine(Path.GetTempPath(), SanitizeFileName(blobItem.Name));

                    if (!Directory.Exists(Path.GetDirectoryName(localFilePath)))
                        Directory.CreateDirectory(Path.GetDirectoryName(localFilePath));

                    await DownloadBlobToFileAsync(blobClient, localFilePath);
                    UpdateStatusLabel($"Downloaded file: {blobItem.Name}");

                    await ProcessDownloadedFileManualAsync(localFilePath);// Manual → request = null
                }
                catch (Exception ex)
                {
                    UpdateStatusLabel($"Error with file '{blobItem.Name}': {ex.Message}");
                }
            }

            //  Show gallery if any images were captured
            if (CapturedImages.Count > 0)
            {
                await Task.Delay(500);
                await MainThread.InvokeOnMainThreadAsync(() =>
                    _navigation.PushAsync(new GalleryPage(CapturedImages)));
            }
            else
            {
                await MainThread.InvokeOnMainThreadAsync(() =>
                    Application.Current.MainPage.DisplayAlert("Notice", "No images were captured.", "OK"));
            }
        }
    }
}

