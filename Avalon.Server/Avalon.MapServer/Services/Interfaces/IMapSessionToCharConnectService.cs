namespace Avalon.MapServer.Services.Interfaces
{
    public interface IMapSessionToCharConnectService
    {
        public bool CreateSession(int accountId, int loginId1, int characterId);
        public bool ExchangeSession(int accountId, int loginId1, int characterId);

    }
}
