using System.Text;
using AzureDoc.IDP.Engine.Models;
using AzureDoc.IDP.Engine.Services;
using AzureDoc.IDP.Processor.Configurations;
using AzureDoc.IDP.Processor.Service.TableParser;
using AzureDoc.IDP.Processor.Service.FileExport;

namespace AzureDoc.IDP.Processor
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine(">>>>Doc Intelligence Service START<<<<");
            //string filePath = @"C:\Users\01101006\Downloads\TEST\ALL.pdf";
            string filePath = @"H:\PDFs\29.pdf";

            // 取得Endpoint,ApiKey
            AzureSettings azureSettings = ConfigLoader.LoadSettings();

            // 掃描PDF
            IDocumentIntelligenceService docIntelligenceService = new DocumentIntelligenceService(azureSettings.Endpoint, azureSettings.ApiKey);
            DocumentResponse ProcessingSummary = await docIntelligenceService.AnalyzeInParallelAsync(filePath);

            // 輸出lines,words,Summary檔案
            IExportService exportService = new FileExportService();
            exportService.ExportAllLogs(ProcessingSummary);

            // 解析表格
            IValveParserService valveTableParser = new ValveTableParserService();
            List<ValveDimensionData> data = valveTableParser.ExtractAll(ProcessingSummary);

            Console.WriteLine($"page\tNPD\tTag No.\tItem\tL\tMinConfidence");
            foreach (var item in data)
            {
                Console.WriteLine($"{item.PageIndex}\t{item.Size}\t{item.TagNo}\t{item.Item}\t{item.L}\t{item.MinConfidence}");
            }



            Console.ReadKey();
        }
    }
}
