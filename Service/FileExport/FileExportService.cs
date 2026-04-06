using AzureDoc.IDP.Engine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureDoc.IDP.Processor.Service.FileExport
{
    public class FileExportService : IExportService
    {
        public void ExportAllLogs(DocumentResponse response)
        {
            if (!Directory.Exists(response.TargetFolder))
                Directory.CreateDirectory(response.TargetFolder);

            ExportSummary(response);
            ExportPageDetails(response);
        }

        private void ExportSummary(DocumentResponse response)
        {
            string path = Path.Combine(response.TargetFolder, $"{Path.GetFileNameWithoutExtension(response.FileName)}-Summary.txt");
            using var writer = new StreamWriter(path, false, Encoding.UTF8);
            writer.WriteLine("==========================================================");
            writer.WriteLine("                   Processing Summary                     ");
            writer.WriteLine("==========================================================");
            writer.WriteLine($"Operation ID    : {response.OperationId}");
            writer.WriteLine($"File Name       : {response.FileName}");
            writer.WriteLine($"Total Pages     : {response.TotalPages}");
            writer.WriteLine($"Start Time      : {response.StartTime:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"End Time        : {response.EndTime:yyyy-MM-dd HH:mm:ss}");
            writer.WriteLine($"Elapsed Time    : {response.TotalDuration.TotalMilliseconds:N0} ms");
            writer.WriteLine($"Success         : {response.IsSuccess}");
            writer.WriteLine("==========================================================");
        }

        private void ExportPageDetails(DocumentResponse response)
        {
            string baseName = Path.GetFileNameWithoutExtension(response.FileName);
            foreach (var result in response.Results.Where(r => r.Value != null))
            {
                // Lines Export
                string linesPath = Path.Combine(response.TargetFolder, $"{baseName}-p{result.Key}-Lines.txt");
                File.WriteAllLines(linesPath, result.Value.Pages[0].Lines.Select(l => l.Content), Encoding.UTF8);

                // Words Export
                string wordsPath = Path.Combine(response.TargetFolder, $"{baseName}-p{result.Key}-Words.txt");
                using var writer = new StreamWriter(wordsPath, false, Encoding.UTF8);
                writer.WriteLine("Index\tConfidence\tContent\tOffset");
                var words = result.Value.Pages[0].Words;
                for (int i = 0; i < words.Count; i++)
                {
                    writer.WriteLine($"{i}\t{words[i].Confidence:F4}\t{words[i].Content}\t{words[i].Span.Index}");
                }
            }
        }
    }
}
