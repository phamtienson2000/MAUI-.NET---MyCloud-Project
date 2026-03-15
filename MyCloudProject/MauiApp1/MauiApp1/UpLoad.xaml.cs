using Azure.Storage.Blobs;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MauiApp1
{
    /// <summary>
    /// Represents a page for selecting and uploading files to an Azure Blob Storage container.
    /// </summary>
    public partial class UploadPage : ContentPage
    {
        private List<string> _selectedFiles;
        private string _connectionString;
        private string _uploadContainerName;

        /// <summary>
        /// Initializes a new instance of the <see cref="UploadPage"/> class with the specified connection string and container name.
        /// </summary>
        /// <param name="connectionString">The Azure Blob Storage connection string.</param>
        /// <param name="uploadcontainerName">The name of the container where files will be uploaded.</param>
        public UploadPage(string connectionString,string uploadcontainerName)
        {
            InitializeComponent();
            _selectedFiles = new List<string>();
            _connectionString = connectionString;
            _uploadContainerName = uploadcontainerName;

        }

        /// <summary>
        /// Handles the "Select Files" button click.
        /// Opens a file picker to allow the user to select one or more `.txt` or `.csv` files.
        /// </summary>
        private async void OnSelectFilesClicked(object sender, EventArgs e)
        {
            // Compatible with Text files and Comma-separated values (csv) files
            // Define file extension for all supported platforms
            var customFileType = new FilePickerFileType(
            new Dictionary<DevicePlatform, IEnumerable<string>>
            {
                    { DevicePlatform.iOS, new[] { ".txt", ".csv" } },
                    { DevicePlatform.Android, new[] {".txt", ".csv" } },
                    { DevicePlatform.WinUI, new[] { ".txt", ".csv" } },
                    { DevicePlatform.Tizen, new[] { ".txt", ".csv" } },
                    { DevicePlatform.macOS, new[] {".txt", ".csv" } }
            });
            // Implement file picker logic here
            var filePickerResult = await FilePicker.PickMultipleAsync(new PickOptions
            {
                FileTypes = customFileType,
                PickerTitle = "Select files to upload"
            });

            if (filePickerResult != null)
            {
                foreach (var file in filePickerResult)
                {
                    _selectedFiles.Add(file.FullPath);
                }
                statusLabel.Text = $"{_selectedFiles.Count} files selected.";
            }
        }

        /// <summary>
        /// Handles the "Upload Files" button click.
        /// Uploads the selected files to the specified Azure Blob container.
        /// </summary>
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
    }
}
