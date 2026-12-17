
using Avalon.CharServer.PacketHandlers;
using Avalon.CharServer.Services;
using Avalon.CharServer.Services.Interfaces;
using Avalon.MapServer;
using Avalon.MapServer.Services;
using Avalon.MapServer.Services.Interfaces;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using Avalon.Shared.Services.Clients;
using Avalon.Shared.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;



var services = new ServiceCollection();

var publicRegisry = new LocalPacketRegistry();
services.AddSingleton(publicRegisry);
services.AddSingleton<ICharacterService, CharacterService>();


services.AddSingleton<PacketDispatcher>();


// 3. Pass the handler method into InternalServerListener


services.AddSingleton(sp =>
{
    var sessionService = sp.GetRequiredService<IMapSessionToCharConnectService>();

    return new InternalServerListener(
        ServerConstants.MapServerInternalPort,
        MapServerPacketRegistry.GetInternalMapServerPacketRegistry(),
        packet =>
        {
            if (packet is CharSessionMapRequest req)
            {
                // Replace AddSession with the method name you defined on IMapSessionToCharConnectService
                bool isValid = sessionService.CreateSession(
                    Convert.ToInt32(req.AccountId),
                    int.Parse(req.LoginId1),
                    Convert.ToInt32(req.CharacterId));

                Console.WriteLine($"[MapServer] Added Session AccountId={req.AccountId} -> {isValid}");

                AvalonPacket response = new CharSessionMapResponse
                {
                    IsSessionCreated = isValid,
                    AccountId = req.AccountId
                };

                return Task.FromResult(response);
            }

            return Task.FromResult<AvalonPacket>(null!);
        });
});

services.AddSingleton<MapTcpServer>();
services.AddSingleton<IMapSessionToCharConnectService, MapSessionToCharConnectService>();

var provider = services.BuildServiceProvider();

var mapServer = provider.GetService<MapTcpServer>();
var internalListener = provider.GetRequiredService<InternalServerListener>();
internalListener.Start();
await mapServer!.StartAsync(ServerConstants.MapServerPort);