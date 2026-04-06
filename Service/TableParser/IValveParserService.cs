using AzureDoc.IDP.Engine.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzureDoc.IDP.Processor.Service.TableParser
{
    public interface IValveParserService
    {
        List<ValveDimensionData> ExtractAll(DocumentResponse response);
    }
}
