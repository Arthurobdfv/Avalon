namespace Avalon.CharServer.Services.Interfaces
{
    public interface IMapSessionVerificationTracker
    {
        bool CompleteVerification(int accountId, bool isValid);
        Task<bool> RegisterPendingVerification(int accountId);
        void CancelPendingVerification(int accountId);
    }
}
