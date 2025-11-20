using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    public  class DataProcessorServiceTests
    {
        public DataProcessorServiceTests() { }

        [Fact]
        public async Task WorkerThreads_GetResult_InUnder2Seconds()
        {
            using var service = new DataProcessorService();

            var tasks = new List<Task<Result>>();
            var sw = Stopwatch.StartNew();

            // simulate 4 worker threads submitting at same time
            for (int i = 0; i < 4; i++)
            {
                var data = new DataObject { Value = i };
                tasks.Add(service.ProcessAsync(data));
            }

            var results = await Task.WhenAll(tasks);

            sw.Stop();

            Assert.True(sw.Elapsed < TimeSpan.FromSeconds(2),
                $"Processing took too long: {sw.Elapsed}");

            Assert.Equal(0, results[0].ProcessedValue);
            Assert.Equal(2, results[1].ProcessedValue);
            Assert.Equal(4, results[2].ProcessedValue);
            Assert.Equal(6, results[3].ProcessedValue);
        }
    }
}
