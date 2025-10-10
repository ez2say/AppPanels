using App.Contracts;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace App.RQ
{
    public class RequestQueue : IInitializable, IDisposable
    {
        private readonly Queue<Func<CancellationToken, Task>> _requestQueue = new Queue<Func<CancellationToken, Task>>();
        private bool _isProcessing;

        public void Initialize()
        {
            Debug.Log("RequestQueue: Initialized");
        }

        public async Task<T> EnqueueRequestAsync<T>(IRequest<T> request, CancellationToken cancellationToken = default)
        {
            var tcs = new TaskCompletionSource<T>();

            lock (_requestQueue)
            {
                _requestQueue.Enqueue(async (ct) =>
                {
                    try
                    {
                        var result = await request.ExecuteAsync(ct);
                        tcs.SetResult(result);
                    }
                    catch (Exception ex)
                    {
                        tcs.SetException(ex);
                    }
                });
            }

            _ = ProcessNextRequestAsync(cancellationToken);
            return await tcs.Task;
        }

        private async Task ProcessNextRequestAsync(CancellationToken cancellationToken)
        {
            if (_isProcessing) return;

            _isProcessing = true;
            try
            {
                while (_requestQueue.Count > 0 && !cancellationToken.IsCancellationRequested)
                {
                    Func<CancellationToken, Task> nextRequest;
                    lock (_requestQueue)
                    {
                        if (_requestQueue.Count == 0) break;
                        nextRequest = _requestQueue.Dequeue();
                    }

                    await nextRequest(cancellationToken);
                }
            }
            finally
            {
                _isProcessing = false;
            }
        }

        public void Dispose()
        {
            Debug.Log("RequestQueue: Disposed");
        }
    }
}