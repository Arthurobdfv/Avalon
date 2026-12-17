using Avalon.CharServer.Services.Interfaces;
using System.Collections.Concurrent;

namespace Avalon.CharServer.Services
{
    public class MapSessionVerificationTracker : IMapSessionVerificationTracker
    {
        private readonly ConcurrentDictionary<int, TaskCompletionSource<bool>> _pending = new();

        public Task<bool> RegisterPendingVerification(int accountId)
        {
            var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pending[accountId] = tcs;
            return tcs.Task;
        }

        public bool CompleteVerification(int accountId, bool isValid)
        {
            if (_pending.TryRemove(accountId, out var tcs))
            {
                return tcs.TrySetResult(isValid);
            }

            return false;
        }

        public void CancelPendingVerification(int accountId)
        {
            if (_pending.TryRemove(accountId, out var tcs))
            {
                tcs.TrySetCanceled();
            }
        }
    }
}
