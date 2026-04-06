using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureDoc.IDP.Processor.Service.TableParser.Models
{
    public class ValveDimensionData
    {
        public string FileName { get; set; }
        public int PageIndex { get; set; }

        // 資料欄位
        public string Size { get; set; }
        public string L { get; set; }
        public string TagNo { get; set; }
        public string Item { get; set; }

        // 信心分數
        public float SizeConfidence { get; set; }
        public float LConfidence { get; set; }
        public float TagNoConfidence { get; set; }
        public float ItemConfidence { get; set; }

        public float MinConfidence => new[] { SizeConfidence, LConfidence, TagNoConfidence, ItemConfidence }.Min();
    }
}
