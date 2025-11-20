using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class DataObject
    {
        public int Value { get; set; }
    }

    public class Result
    {
        public int ProcessedValue { get; set; }
    }

    /// <summary>
    /// Non-reentrant singleton GPU processor.
    /// Always takes 1 second regardless of input length.
    /// </summary>
    public sealed class DataProcessor
    {
        private static readonly Lazy<DataProcessor> _instance =
            new(() => new DataProcessor());

        public static DataProcessor Instance => _instance.Value;

        private DataProcessor() { }

        public Result[] ProcessData(DataObject[] data)
        {
            // Simulated 1-second GPU processing
            Thread.Sleep(1000);
            return data.Select(d => new Result { ProcessedValue = d.Value * 2 }).ToArray();
        }
    }

}
