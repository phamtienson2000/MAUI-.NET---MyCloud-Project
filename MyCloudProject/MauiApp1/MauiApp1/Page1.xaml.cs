using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using MauiApp1.ViewModel;
using Microsoft.Maui.Media;

namespace MauiApp1;
public partial class Page1 : ContentPage
{
    public string[] EntryCellValues { get; set; }
    private string ConnectionString { get; set; }
    private string ContainerName { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="Page1"/> class with the specified SDR matrix and configuration.
    /// It sets up the drawing canvas size dynamically based on the SDR data and assigns parameters to the view model.
    /// </summary>
    /// <param name="activeCellsColumn">A 2D integer array representing active SDR cells per column.</param>
    /// <param name="entryCellValues">An array of parameters used to describe or annotate each SDR column.</param>
    /// <param name="connectionString">The Azure Storage connection string for accessing Blob resources.</param>
    /// <param name="containerName">The name of the Blob container used for storing screenshots.</param>
    public Page1(int[][] activeCellsColumn, string[] entryCellValues, string connectionString, string containerName)
    {
        InitializeComponent();
     
        ConnectionString = connectionString;
        ContainerName = containerName;
        // Define source of drawing method
        var graphicsView = this.DrawableView;
        var graphicsdrawable = (Page1ViewModel)graphicsView.Drawable;

        // Parse a list of parameters and a matrix of SDR values
        EntryCellValues = entryCellValues;
        graphicsdrawable.Vectors = activeCellsColumn;
        graphicsdrawable.GraphPara = entryCellValues;

        // Define vertical screen size based on maximum cell value
        // Take the maximum value to set upper limit of the height
        float Rectwidth;
        float Rectspacing;
        int maxCellValue = 0;

        foreach (var column in activeCellsColumn)
        {
            foreach (var value in column)
            {
                if (value > maxCellValue)
                {
                    maxCellValue = value;
                }
            }
        }

        graphicsView.HeightRequest = maxCellValue / 10 + 200;
        HeightRequest = graphicsView.HeightRequest;

        // Define horizontal screen size based on total SDR columns
        int max_xvalue = activeCellsColumn.Length;

        if (max_xvalue < 31)
        {
            Rectwidth = 20;
            Rectspacing = 10;

            graphicsView.WidthRequest = 350 + max_xvalue * (Rectwidth + Rectspacing);
            WidthRequest = graphicsView.WidthRequest;
        }
        else
        {
            Rectwidth = 5;
            Rectspacing = 2;
            if (max_xvalue < 5100)
            {
                graphicsView.WidthRequest = 200 + max_xvalue * (Rectwidth + Rectspacing);
                WidthRequest = graphicsView.WidthRequest;
            }
            else
            {
                // Warning message of the significant rows of data
                DisplayAlert("File Index Alert", "The file index exceeds the width of the view.", "OK");
            }
        }

        // Assign extra variables in graphicsdrawable
        graphicsdrawable.widthRequest = (float)WidthRequest;
        graphicsdrawable.heightRequest = (float)HeightRequest;
        graphicsdrawable.rectangleSpacing = Rectspacing;
        graphicsdrawable.rectangleWidth = Rectwidth;
        graphicsView.Invalidate();
       
    }

    /// <summary>
    /// Captures a screenshot of the current GraphicsView, uploads it to Azure Blob Storage as a PNG,
    /// and returns the image as an <see cref="ImageSource"/> for preview.
    /// </summary>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The task result contains an <see cref="ImageSource"/> object if successful; otherwise, <c>null</c>.
    /// </returns>
    public async Task<ImageSource> SaveScreenshotToBlobStorage()
    {
        await Task.Delay(300); // 

        var screenshotResult = await DrawableView.CaptureAsync();

        if (screenshotResult != null)
        {
            using var stream = await screenshotResult.OpenReadAsync();

            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);

            // ? Clone b?ng byte array ð? dùng l?i nhi?u l?n
            byte[] imageBytes = memoryStream.ToArray();

            // ?? Upload to Azure Blob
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
}

