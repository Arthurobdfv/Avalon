using Avalon.CharServer.PacketRegistry;
using Avalon.CharServer.Services.Interfaces;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services.Clients;

namespace Avalon.CharServer.Network
{
    public class LoginServerInternalClient : InternalServerClient
    {
        private readonly ISessionVerificationTracker _tracker;

        public LoginServerInternalClient(ISessionVerificationTracker tracker)
            : base(
                ServerConstants.LoginServerInternalPort,
                InternalCharPacketRegistry.GetInternalCharServerPacketRegistry(),
                packet => HandleIncomingPacket(packet, tracker))
        {
            _tracker = tracker;
        }

        private static void HandleIncomingPacket(AvalonPacket packet, ISessionVerificationTracker tracker)
        {
            if (packet is VerifySessionResponse verifyRes)
            {
                Console.WriteLine($"[CharServer] Received VerifySessionResponse for AccountId={verifyRes.RequestedAccountId}: {verifyRes.IsValidSession}");
                tracker.CompleteVerification(verifyRes.RequestedAccountId, verifyRes.IsValidSession);
            }
        }

        public async Task<bool> VerifySessionAsync(int accountId, int loginId1, int loginId2, TimeSpan timeout)
        {
            var verificationTask = _tracker.RegisterPendingVerification(accountId);
            try
            {
                await SendAsync(new VerifySessionRequest
                {
                    AccountId = accountId,
                    LoginId1 = loginId1,
                    LoginId2 = loginId2
                });

                return await verificationTask.WaitAsync(timeout);
            }
            finally
            {
                _tracker.CancelPendingVerification(accountId);
            }
        }
    }
}