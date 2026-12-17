using Avalon.MapServer.Services.Interfaces;
using System.Collections.Concurrent;

namespace Avalon.MapServer.Services
{
    public class MapSessionToCharConnectService : IMapSessionToCharConnectService
    {
        private ConcurrentDictionary<int, (int LoginId1, int CharId)> activeSessions = new ConcurrentDictionary<int, (int LoginId1, int CharId)>();

        public bool CreateSession(int accountId, int loginId1, int characterId)
        {
            return activeSessions.TryAdd(accountId, (loginId1, characterId));
        }

        public bool ExchangeSession(int accountId, int loginId1, int characterId)
        {
            var removedSession = activeSessions.TryRemove(accountId, out var session);
            if (removedSession)
            {
                return loginId1 == session.LoginId1 && characterId == session.CharId;
            }
            return false;
        }
    }
}
