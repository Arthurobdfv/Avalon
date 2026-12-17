using Avalon.LoginServer.PacketRegistry;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using Avalon.Shared.Services.Clients;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

// 1. State owned exclusively by LoginServer
var activeSessions = new ConcurrentDictionary<int, (int LoginId1, int LoginId2)>();

// 2. Scoped registry containing ONLY internal packets
var internalRegistry = InternalLoginPacketRegistry.GetInternalLoginServerPacketRegistry();

// 3. Pass the handler method into InternalServerListener
var internalListener = new InternalServerListener(
    ServerConstants.LoginServerInternalPort,
    internalRegistry,
    HandleInternalPacketAsync);

internalListener.Start();

// 4. LoginServer's own business logic for internal packets
Task<AvalonPacket> HandleInternalPacketAsync(AvalonPacket packet)
{
    if (packet is VerifySessionRequest req)
    {
        bool isValid = activeSessions.TryRemove(req.AccountId, out var tokens)
                       && tokens.LoginId1 == req.LoginId1
                       && tokens.LoginId2 == req.LoginId2;

        Console.WriteLine($"[LoginServer] Verified AccountId={req.AccountId} -> {isValid}");

        AvalonPacket response = new VerifySessionResponse
        {
            RequestedAccountId = req.AccountId,
            IsValidSession = isValid
        };

        return Task.FromResult(response);
    }

    return Task.FromResult<AvalonPacket>(null!);
}

// 5. Scoped registry containing ONLY public login packets
var publicRegistry = new LocalPacketRegistry();
publicRegistry.RegisterPacket<LoginRequest>();
publicRegistry.RegisterPacket<LoginResponse>();

var publicListener = new TcpListener(IPAddress.Any, ServerConstants.LoginServerPort);
publicListener.Start();
Console.WriteLine($"[LoginServer] Listening for players on port {ServerConstants.LoginServerPort}...");

// 6. Keep the main thread alive accepting player connections
while (true)
{
    TcpClient client = await publicListener.AcceptTcpClientAsync();
    Console.WriteLine($"[LoginServer] Player connected: {client.Client.RemoteEndPoint}");
    _ = HandlePlayerClientAsync(client, publicRegistry, activeSessions);
}


static async Task HandlePlayerClientAsync(
    TcpClient client,
    LocalPacketRegistry publicRegistry,
    ConcurrentDictionary<int, (int LoginId1, int LoginId2)> activeSessions)
{
    using (client)
    using (NetworkStream stream = client.GetStream())
    {
        var buffer = new PacketStreamBuffer(publicRegistry);
        byte[] chunk = new byte[1024];

        try
        {
            while (true)
            {
                int bytesRead = await stream.ReadAsync(chunk, 0, chunk.Length);
                if (bytesRead == 0) break;

                buffer.PushBytes(chunk, bytesRead);

                while (buffer.TryReadPacket(out AvalonPacket packet))
                {
                    if (packet is LoginRequest loginReq)
                    {
                        // Temporary mock validation until database integration
                        bool isValid = loginReq.Username == "arthur" && loginReq.Password == "1234";

                        int accountId = 2000001;
                        int loginId1 = Random.Shared.Next(100000, 999999);
                        int loginId2 = Random.Shared.Next(100000, 999999);

                        if (isValid)
                        {
                            // Store the single-use ticket for CharServer's VerifySessionRequest
                            activeSessions[accountId] = (loginId1, loginId2);
                        }

                        var response = new LoginResponse
                        {
                            Success = isValid,
                            AccountId = isValid ? accountId : -1,
                            LoginId1 = isValid ? loginId1 : 0,
                            LoginId2 = isValid ? loginId2 : 0,
                            CharServerIp = "127.0.0.1",
                            CharServerPort = ServerConstants.CharServerPort
                        };

                        byte[] replyBytes = response.ToBytes();
                        await stream.WriteAsync(replyBytes, 0, replyBytes.Length);
                        Console.WriteLine($"[LoginServer] Login attempt for '{loginReq.Username}': {isValid}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[LoginServer] Player socket error: {ex.Message}");
        }
    }
}