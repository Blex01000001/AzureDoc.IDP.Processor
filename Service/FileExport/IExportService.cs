using AzureDoc.IDP.Engine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureDoc.IDP.Processor.Service.FileExport
{
    public interface IExportService
    {
        void ExportAllLogs(DocumentResponse response);
    }
}
