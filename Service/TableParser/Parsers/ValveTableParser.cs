using Azure.AI.FormRecognizer.DocumentAnalysis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using AzureDoc.IDP.Processor.Service.TableParser.Models;
using AzureDoc.IDP.Engine.Models;

namespace AzureDoc.IDP.Processor.Service.TableParser.Parsers
{
    public class ValveTableParser
    {
        public string CleanValue(string input) => input?.Replace("|", "").Trim() ?? "";

        public List<ValveDimensionData> Parse(AnalyzeResult result, string fileName, int pageIndex)
        {
            var list = new List<ValveDimensionData>();

            foreach (var table in result.Tables)
            {
                // 1. 取得標題列並找出欄位索引
                var headers = table.Cells.Where(c => c.RowIndex == 0).ToList();

                int? colSize = headers.FirstOrDefault(c => c.Content.Contains("SIZE", StringComparison.OrdinalIgnoreCase))?.ColumnIndex;
                int? colL = headers.FirstOrDefault(c => c.Content.Trim().Equals("L", StringComparison.OrdinalIgnoreCase))?.ColumnIndex;
                int? colTag = headers.FirstOrDefault(c => c.Content.Contains("Tag", StringComparison.OrdinalIgnoreCase))?.ColumnIndex;
                int? colItem = headers.FirstOrDefault(c => c.Content.StartsWith("Item", StringComparison.OrdinalIgnoreCase))?.ColumnIndex;

                foreach (var item in headers)
                {
                    Console.WriteLine($"{item.Content}");
                }
                // 2. 檢查四大關鍵欄位是否都存在
                if (colSize.HasValue && colL.HasValue && colTag.HasValue && colItem.HasValue)
                {
                    for (int i = 1; i < table.RowCount; i++)
                    {
                        var row = table.Cells.Where(c => c.RowIndex == i).ToList();

                        var sCell = row.FirstOrDefault(c => c.ColumnIndex == colSize);
                        var lCell = row.FirstOrDefault(c => c.ColumnIndex == colL);
                        var tCell = row.FirstOrDefault(c => c.ColumnIndex == colTag);
                        var iCell = row.FirstOrDefault(c => c.ColumnIndex == colItem);

                        list.Add(new ValveDimensionData
                        {
                            FileName = fileName,
                            PageIndex = pageIndex,
                            Size = CleanValue(sCell?.Content),
                            L = CleanValue(lCell?.Content),
                            TagNo = CleanValue(tCell?.Content),
                            Item = CleanValue(iCell?.Content),

                            // 使用優化後的信心分數計算邏輯
                            SizeConfidence = CalculateCellConfidence(result, sCell),
                            LConfidence = CalculateCellConfidence(result, lCell),
                            TagNoConfidence = CalculateCellConfidence(result, tCell),
                            ItemConfidence = CalculateCellConfidence(result, iCell)
                        });
                    }
                }
            }
            return list;
        }

        /// <summary>
        /// 業界標準做法：利用 Span 範圍比對 Word 信心分數
        /// </summary>
        private float CalculateCellConfidence(AnalyzeResult result, DocumentTableCell cell)
        {
            if (cell == null || cell.Spans.Count == 0) return 0f;

            var cellSpan = cell.Spans[0];

            // 找出所有落在該 Cell Span 範圍內的 Words (跨頁處理)
            var relatedWords = result.Pages
                .SelectMany(p => p.Words)
                .Where(w => w.Span.Index >= cellSpan.Index &&
                            (w.Span.Index + w.Span.Length) <= (cellSpan.Index + cellSpan.Length))
                .ToList();

            if (!relatedWords.Any()) return 1.0f; // 若為空白格，通常視為完全辨識正確

            return relatedWords.Average(w => w.Confidence);
        }
    }
}
