using MauiApp1.ViewModel;
using Microsoft.Maui.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Queues;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using Azure.Core;
using Azure.Storage.Queues.Models;


namespace MauiApp1
{
    /// <summary>
    /// The main landing page for the application, handling user interaction for uploading files,
    /// listening to Azure Queue messages, generating output, and sending messages to the queue.
    /// </summary>
    public partial class MainPage : ContentPage
    {
        private QueueMessageListener ?_listener;
        private CancellationTokenSource ?_cts;
        private string ?_statusMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="MainPage"/> class.
        /// </summary>
        public MainPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Handles the event when the "Upload Files" button is clicked.
        /// Navigates to the <see cref="UploadPage"/> if inputs are valid.
        /// </summary>
        private async void OnUploadFilesClicked(object sender, EventArgs e)
        {
            string connectionString = ConnectionStringEntry.Text;
            string containerName = uploadContainerNameEntry.Text;
            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(containerName))
            {
                await DisplayAlert("Error", "Please enter Connection String and Upload BlobStorage Name.", "OK");
                return;
            }
            await Navigation.PushAsync(new UploadPage(connectionString, containerName));
        }

        /// <summary>
        /// Gets or sets the status message displayed in the UI.
        /// Triggers UI updates via <see cref="OnPropertyChanged"/>.
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set
            {
                _statusMessage = value;
                OnPropertyChanged(nameof(StatusMessage));
            }
        }

        /// <summary>
        /// Handles the event when the "Generate Output" button is clicked.
        /// Initializes a <see cref="QueueMessageListener"/> to process all blobs in the upload container.
        /// </summary>
        private async void GenerateOutput(object sender, EventArgs e)
        {
            var entryCellValues = GetEntryCellValues();
            string connectionString = ConnectionStringEntry.Text;
            string savedcontainerName = saveContainerNameEntry.Text;
            string uploadcontainerName= uploadContainerNameEntry.Text;
            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(savedcontainerName))
            {
                await DisplayAlert("Missing Info", "Please enter connection string and container name.", "OK");
                return;
            }

            var listener = new QueueMessageListener(
                connectionString,
                queueName: "", // nul;
                containerName: savedcontainerName,
                statusLabel: StatusLabel,
                navigation: Navigation,
                entryCellValues: entryCellValues
            );

            await listener.ProcessAllFilesInContainerAsync(uploadcontainerName, connectionString);
        }

        /// <summary>
        /// Retrieves the values entered in the configuration form fields and returns them as a string array.
        /// </summary>
        /// <returns>An array of strings containing form inputs.</returns>
        private string[] GetEntryCellValues()
        {
            return new string[]
            {
        GraphNameEntry.Text,
        MaxCyclesEntry.Text,
        HighlightTouchEntry.Text,
        XaxisTitleEntry.Text,
        YaxisTitleEntry.Text,
        MinRangeEntry.Text,
        MaxRangeEntry.Text,
        SavedNameEntry.Text
            };
        }

        /// <summary>
        /// Handles the event when the "Start Listening" button is clicked.
        /// Starts listening to the specified Azure Queue and triggers processing.
        /// </summary>
        private async void OnStartListeningClicked(object sender, EventArgs e)
        {
            string connectionString = ConnectionStringEntry.Text;
            string queueName = QueueNameEntry.Text;
            string containerName = saveContainerNameEntry.Text;
            var entryCellValues = GetEntryCellValues();

            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(queueName))
            {
                await DisplayAlert("Missing Input", "Connection String or Queue Name are empty. Please enter valid connection string and queue name.", "OK");
                return;
            }
            if (entryCellValues.All(string.IsNullOrWhiteSpace))
            {
                await DisplayAlert("Missing Input", "All fields are empty. Please enter all configuration values before starting.", "OK");
                return;
            }
           

            _listener = new QueueMessageListener(connectionString, queueName, containerName, StatusLabel, Navigation,entryCellValues);

            _cts = new CancellationTokenSource();

            Task.Run(async () => await _listener.ListenToMessagesAsync(_cts.Token));

            StatusMessage  = "Status: Listening...";
        }


        /// <summary>
        /// Handles the event when the "Stop Listening" button is clicked.
        /// Cancels the queue listening process.
        /// </summary>
        private void OnStopListeningClicked(object sender, EventArgs e)
        {
            _cts?.Cancel();
            StatusMessage = "Status: Stopped";
        }

        /// <summary>
        /// Handles the event when the "Send Message" button is clicked.
        /// Sends the message content to the specified Azure Queue.
        /// </summary>
        private async void OnSendMessageButtonClicked(object sender, EventArgs e)
        {
            string message = MessageEditor.Text;
            string connectionString = ConnectionStringEntry.Text;
            string queueName = QueueNameEntry.Text;
            if (string.IsNullOrWhiteSpace(message))
            {
                await DisplayAlert("Error", "Please enter a message.", "OK");
                return;
            }
            if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(queueName))
            {
                await DisplayAlert("Missing input", "Please enter a connection string and queue name.", "OK");
                return;
            }

            await SendMessageToQueue(message);
        }

        /// <summary>
        /// Sends a given message to an Azure Queue after ensuring the queue exists.
        /// </summary>
        /// <param name="message">The message string to send to the queue.</param>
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
    }
}

