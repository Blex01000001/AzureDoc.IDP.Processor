using AzureDoc.IDP.Engine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AzureDoc.IDP.Processor.Service.TableParser.Parsers;

namespace AzureDoc.IDP.Processor.Service.TableParser
{
    public class ValveTableParserService : IValveParserService
    {
        private readonly ValveTableParser _parser = new();

        /// <summary>
        /// 彙整所有頁面的辨識結果並提取數據
        /// </summary>
        public List<ValveDimensionData> ExtractAll(DocumentResponse response)
        {
            if (response == null || !response.Results.Any())
                return new List<ValveDimensionData>();

            // 使用 SelectMany 攤平所有頁面的結果
            return response.Results
                .Where(r => r.Value != null)
                .SelectMany(r => _parser.Parse(r.Value, response.FileName, r.Key))
                .ToList();
        }
    }
}
