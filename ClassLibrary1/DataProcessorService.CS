using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary1
{
    public class DataProcessorService : IDisposable
    {
        private class Request
        {
            public DataObject Data { get; set; }
            public TaskCompletionSource<Result> Tcs { get; set; }
        }

        private readonly BlockingCollection<Request> _queue = new();
        private readonly CancellationTokenSource _cts = new();
        private readonly Task _workerTask;

        public DataProcessorService()
        {
            _workerTask = Task.Run(BatchWorkerLoop);
        }

        public Task<Result> ProcessAsync(DataObject data)
        {
            var req = new Request
            {
                Data = data,
                Tcs = new TaskCompletionSource<Result>(TaskCreationOptions.RunContinuationsAsynchronously)
            };

            _queue.Add(req);
            return req.Tcs.Task;
        }

        private void BatchWorkerLoop()
        {
            while (!_cts.IsCancellationRequested)
            {
                try
                {
                    // Take first item (blocking)
                    if (!_queue.TryTake(out var first, Timeout.Infinite, _cts.Token))
                        continue;

                    var batch = new List<Request> { first };

                    // Try to take up to 3 additional items with small timeout to allow batching
                    for (int i = 0; i < 3; i++)
                    {
                        if (_queue.TryTake(out var item, 100))
                            batch.Add(item);
                        else
                            break;
                    }

                    // Prepare GPU batch request
                    var input = batch.Select(r => r.Data).ToArray();
                    var results = DataProcessor.Instance.ProcessData(input);

                    // Return results
                    for (int i = 0; i < batch.Count; i++)
                        batch[i].Tcs.SetResult(results[i]);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }

        public void Dispose()
        {
            _cts.Cancel();
            _queue.CompleteAdding();
            _workerTask.Wait();
        }
    }

}
