using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1
{
    /// <summary>
    /// Represents a message containing configuration details for an experiment request,
    /// including Azure Blob Storage connection information.
    /// </summary>
    public class ExperimentRequestMessage
    {
        public string StorageConnectionString { get; set; }
        public string UploadBlobStorageName { get; set; }
        public string SavedBlobStorageName { get; set; }
    }
}

