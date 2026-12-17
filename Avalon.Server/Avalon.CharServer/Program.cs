using Avalon.CharServer.InternalServerClients;
using Avalon.CharServer.Network;
using Avalon.CharServer.PacketHandlers;
using Avalon.CharServer.PacketRegistry;
using Avalon.CharServer.Services;
using Avalon.CharServer.Services.Interfaces;
using Avalon.Infrastructure;
using Avalon.Infrastructure.Sqlite;
using Avalon.Shared.Constants;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using Avalon.Shared.Services.Clients;
using Avalon.Shared.Services.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// 1. Registros de Pacotes Públicos (Unity <-> CharServer)
var publicRegistry = new LocalPacketRegistry();
publicRegistry.RegisterPacket<CharConnectRequest>();
publicRegistry.RegisterPacket<CharConnectResponse>();
publicRegistry.RegisterPacket<CreateCharacterRequest>();
publicRegistry.RegisterPacket<CreateCharacterResponse>();
publicRegistry.RegisterPacket<SelectCharacterRequest>();
publicRegistry.RegisterPacket<SelectCharacterResponse>();
services.AddSingleton(publicRegistry);

// 2. Serviços e Estado Compartilhado
services.AddSingleton<ISessionVerificationTracker, SessionVerificationTracker>();
services.AddSingleton<IMapSessionVerificationTracker, MapSessionVerificationTracker>();
services.AddSingleton<ICharacterService, CharacterService>();


Directory.CreateDirectory("Data");
var connectionString = new SqliteConnectionStringBuilder
{
    DataSource = "Data/avalon.db",
    Mode = SqliteOpenMode.ReadWriteCreate,
    Cache = SqliteCacheMode.Shared,
    ForeignKeys = true
}.ToString();

// 2. Initialize native SQLite provider + create tables & seed data BEFORE accepting connections
await SqliteDatabaseInitializer.InitializeAsync(connectionString);
services.RegisterInfraServices();

// 3. Handlers, Dispatcher e Servidor TCP
services.AddSingleton<IPacketHandler, CharConnectHandler>();
services.AddSingleton<IPacketHandler, CreateCharacterHandler>();
services.AddSingleton<IPacketHandler, CharacterSelectHandler>();
services.AddSingleton<PacketDispatcher>();
services.AddSingleton<CharTcpServer>();


services.AddSingleton<LoginServerInternalClient>();
services.AddSingleton<MapServerInternalClient>();

var provider = services.BuildServiceProvider();

var loginInternalConnection = provider.GetService<LoginServerInternalClient>();
var mapInternalConnection = provider.GetService<MapServerInternalClient>();

var charServer = provider.GetService<CharTcpServer>();

Console.WriteLine("[CharServer] Starting the LoginInternalConnection");
loginInternalConnection!.Start();
mapInternalConnection!.Start();
Console.WriteLine("[CharServer] Starting the CharServer");
await charServer!.StartAsync(ServerConstants.CharServerPort);

