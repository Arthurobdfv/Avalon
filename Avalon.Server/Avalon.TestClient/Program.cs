using Avalon.Shared.Packets;
using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Packets.LoginFlow;
using Avalon.Shared.Services;
using System.Diagnostics;
using System.Net.Sockets;

// 1. Register all packets the client sends or receives
var clientRegistry = new LocalPacketRegistry();
clientRegistry.RegisterPacket<LoginRequest>();
clientRegistry.RegisterPacket<LoginResponse>();
clientRegistry.RegisterPacket<CharConnectRequest>();
clientRegistry.RegisterPacket<CharConnectResponse>();
clientRegistry.RegisterPacket<CreateCharacterRequest>();
clientRegistry.RegisterPacket<CreateCharacterResponse>();
clientRegistry.RegisterPacket<SelectCharacterRequest>();
clientRegistry.RegisterPacket<SelectCharacterResponse>();

int defaultTimeoutInSeconds = 120;

void Log(string tag, string message) =>
    Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] [{tag}] {message}");

async Task<TPacket> WaitForPacketAsync<TPacket>(
    NetworkStream stream,
    PacketStreamBuffer buffer,
    string context,
    int timeoutMs = 120 * 1000)
    where TPacket : AvalonPacket
{
    var sw = Stopwatch.StartNew();
    using var cts = new CancellationTokenSource(timeoutMs);
    byte[] chunk = new byte[1024];

    Log("NET", $"[{context}] Waiting for {typeof(TPacket).Name} (timeout={timeoutMs}ms)...");

    try
    {
        while (true)
        {
            if (buffer.TryReadPacket(out AvalonPacket packet))
            {
                Log("NET", $"[{context}] Received packet: {packet.GetType().Name} in {sw.ElapsedMilliseconds}ms");
                if (packet is TPacket typedPacket)
                    return typedPacket;

                Log("WARN", $"[{context}] Expected {typeof(TPacket).Name} but got {packet.GetType().Name}; continuing to read...");
            }

            int bytesRead = await stream.ReadAsync(chunk, 0, chunk.Length, cts.Token);
            if (bytesRead == 0)
                throw new Exception($"Server closed the connection while waiting for {typeof(TPacket).Name} (after {sw.ElapsedMilliseconds}ms).");

            Log("NET", $"[{context}] Read {bytesRead} byte(s) from stream.");
            buffer.PushBytes(chunk, bytesRead);
        }
    }
    catch (OperationCanceledException)
    {
        throw new TimeoutException($"Timed out after {timeoutMs}ms waiting for {typeof(TPacket).Name} in [{context}].");
    }
}

async Task<LoginResponse> LoginAsync(string username, string password, string context)
{
    Log("LOGIN", $"[{context}] Connecting to LoginServer 127.0.0.1:6900 as '{username}'...");
    using var client = new TcpClient();
    await client.ConnectAsync("127.0.0.1", 6900);
    Log("LOGIN", $"[{context}] Connected to LoginServer.");

    using NetworkStream stream = client.GetStream();
    var buffer = new PacketStreamBuffer(clientRegistry);

    var reqBytes = new LoginRequest { Username = username, Password = password }.ToBytes();
    Log("LOGIN", $"[{context}] Sending LoginRequest ({reqBytes.Length} bytes)...");
    await stream.WriteAsync(reqBytes);

    var res = await WaitForPacketAsync<LoginResponse>(stream, buffer, context);
    Log("LOGIN", $"[{context}] LoginResponse -> Success={res.Success}, AccountId={res.AccountId}, Tokens=({res.LoginId1}, {res.LoginId2}), CharServer={res.CharServerIp}:{res.CharServerPort}");

    client.Client.Shutdown(SocketShutdown.Send);
    Log("LOGIN", $"[{context}] Sent TCP FIN to LoginServer.");
    return res;
}

// =========================================================================
// Step 1: Authenticate with LoginServer
// =========================================================================
Console.WriteLine("\n==================== STEP 1: LoginRequest ====================");
LoginResponse loginRes;
try
{
    loginRes = await LoginAsync("arthur", "1234", "Step1-Login");
    if (!loginRes.Success)
    {
        Log("FAIL", "Step 1 failed: LoginResponse.Success was false. Aborting remaining steps.");
        Console.WriteLine("\nPress ENTER to exit...");
        Console.ReadLine();
        return;
    }
    Log("PASS", "Step 1 passed: Authenticated with LoginServer.");
}
catch (Exception ex)
{
    Log("FAIL", $"Step 1 exception: {ex.Message}");
    Console.WriteLine("\nPress ENTER to exit...");
    Console.ReadLine();
    return;
}

// =========================================================================
// Step 2: Connect to CharServer & Inspect Slots
// =========================================================================
Console.WriteLine($"\n==================== STEP 2: CharConnectRequest -> {loginRes.CharServerIp}:{loginRes.CharServerPort} ====================");
try
{
    using var charClient = new TcpClient();
    Log("CHAR", $"Connecting to CharServer {loginRes.CharServerIp}:{loginRes.CharServerPort}...");
    await charClient.ConnectAsync(loginRes.CharServerIp, loginRes.CharServerPort);
    Log("CHAR", "Connected to CharServer.");

    using NetworkStream charStream = charClient.GetStream();
    var charBuffer = new PacketStreamBuffer(clientRegistry);

    var connectBytes = new CharConnectRequest
    {
        AccountId = loginRes.AccountId,
        LoginId1 = loginRes.LoginId1,
        LoginId2 = loginRes.LoginId2
    }.ToBytes();

    Log("CHAR", $"Sending CharConnectRequest (AccountId={loginRes.AccountId}, {connectBytes.Length} bytes)...");
    await charStream.WriteAsync(connectBytes);

    CharConnectResponse charRes = await WaitForPacketAsync<CharConnectResponse>(charStream, charBuffer, "Step2-CharConnect");
    var slots = charRes.CharacterSlots.Items;
    Log("PASS", $"Received {slots.Count} character slot(s):");

    for (int i = 0; i < slots.Count; i++)
    {
        var slot = slots[i];
        if (slot == null)
            Console.WriteLine($"  Slot [{i,2}]: [LOCKED / NULL]");
        else if (slot.IsEmpty || slot.CharData == null)
            Console.WriteLine($"  Slot [{i,2}]: [EMPTY]");
        else
            Console.WriteLine($"  Slot [{i,2}]: {slot.CharData.Name} (Lv.{slot.CharData.BaseLevel} | Job:{slot.CharData.JobId} | Map:{slot.CharData.LastMap})");
    }

    charClient.Client.Shutdown(SocketShutdown.Send);
    Log("CHAR", "Sent TCP FIN to CharServer.");
}
catch (Exception ex)
{
    Log("FAIL", $"Step 2 exception: {ex}");
}

// =========================================================================
// Step 3: Replay Attempt (Should Still Be Rejected)
// =========================================================================
Console.WriteLine("\n==================== STEP 3: Replay Attempt (Same Tokens) ====================");
try
{
    using var replayClient = new TcpClient();
    Log("REPLAY", $"Connecting to CharServer {loginRes.CharServerIp}:{loginRes.CharServerPort}...");
    await replayClient.ConnectAsync(loginRes.CharServerIp, loginRes.CharServerPort);

    using NetworkStream replayStream = replayClient.GetStream();
    var replayBytes = new CharConnectRequest
    {
        AccountId = loginRes.AccountId,
        LoginId1 = loginRes.LoginId1,
        LoginId2 = loginRes.LoginId2
    }.ToBytes();

    Log("REPLAY", $"Sending replayed CharConnectRequest (AccountId={loginRes.AccountId}, Tokens=({loginRes.LoginId1}, {loginRes.LoginId2}))...");
    await replayStream.WriteAsync(replayBytes);

    byte[] probeBuffer = new byte[1];
    Task<int> readTask = replayStream.ReadAsync(probeBuffer, 0, probeBuffer.Length);
    Task completed = await Task.WhenAny(readTask, Task.Delay(2000));

    if (completed != readTask)
    {
        Log("FAIL", "Timed out after 2000ms: CharServer kept the socket open on a replayed ticket.");
    }
    else
    {
        int bytesRead = await readTask;
        Log(bytesRead == 0 ? "PASS" : "FAIL",
            bytesRead == 0
                ? "CharServer rejected the replayed ticket and closed the socket (0 bytes read)."
                : $"CharServer sent {bytesRead} byte(s) back instead of closing the socket!");
    }
}
catch (Exception ex)
{
    Log("FAIL", $"Step 3 exception: {ex}");
}

// =========================================================================
// Step 4: Fresh Login + Create Character Flow
// =========================================================================
Console.WriteLine("\n==================== STEP 4: Login + Create Character Flow ====================");
try
{
    var charCreateLoginRes = await LoginAsync("arthur", "1234", "Step4-Login");
    if (!charCreateLoginRes.Success)
    {
        Log("FAIL", "Step 4 aborted: Fresh login failed.");
    }
    else
    {
        byte targetSlot = 0;
        bool foundEmptySlot = false;
        string testCharName = $"Arthur_{Random.Shared.Next(100, 999)}";

        using (var charCreateClient = new TcpClient())
        {
            Log("CREATE", $"Connecting to CharServer {charCreateLoginRes.CharServerIp}:{charCreateLoginRes.CharServerPort}...");
            await charCreateClient.ConnectAsync(charCreateLoginRes.CharServerIp, charCreateLoginRes.CharServerPort);
            using NetworkStream charCreateStream = charCreateClient.GetStream();
            var charCreateBuffer = new PacketStreamBuffer(clientRegistry);

            // 4a. Authenticate session on CharServer & inspect initial slots
            Log("CREATE", "4a. Authenticating CharServer session...");
            await charCreateStream.WriteAsync(new CharConnectRequest
            {
                AccountId = charCreateLoginRes.AccountId,
                LoginId1 = charCreateLoginRes.LoginId1,
                LoginId2 = charCreateLoginRes.LoginId2
            }.ToBytes());

            var initialCharRes = await WaitForPacketAsync<CharConnectResponse>(charCreateStream, charCreateBuffer, "Step4a-InitialSlots");
            var slots = initialCharRes.CharacterSlots.Items;

            for (byte i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot != null && (slot.IsEmpty || slot.CharData == null))
                {
                    targetSlot = i;
                    foundEmptySlot = true;
                    break;
                }
            }

            Log("CREATE", foundEmptySlot
                ? $"Selected empty targetSlot={targetSlot} out of {slots.Count} total slots."
                : $"No empty slots found among {slots.Count} slots; defaulting to targetSlot={targetSlot}.");

            // 4b. Create valid character (Expect SUCCESS)
            Log("CREATE", $"4b. Sending CreateCharacterRequest -> Name='{testCharName}', Slot={targetSlot}, Body=0, Hair=1, Color=2");
            await charCreateStream.WriteAsync(new CreateCharacterRequest
            {
                CharacterName = testCharName,
                CharacterSlot = targetSlot,
                BodyType = 0,
                Hairstyle = 1,
                HairColor = 2
            }.ToBytes());

            var createRes = await WaitForPacketAsync<CreateCharacterResponse>(charCreateStream, charCreateBuffer, "Step4b-CreateValid");
            Log(createRes.ResultStatus == CharOperationStatusEnum.SUCCESS ? "PASS" : "FAIL",
                $"4b. Create valid character -> Expected={CharOperationStatusEnum.SUCCESS}, Actual={createRes.ResultStatus}");

            // 4c. Duplicate Name Check on a different slot (Expect NAME_ALREADY_EXISTS)
            byte nextSlot = (byte)((targetSlot + 1) % slots.Count);
            Log("CREATE", $"4c. Sending duplicate name CreateCharacterRequest -> Name='{testCharName}', Slot={nextSlot}");
            await charCreateStream.WriteAsync(new CreateCharacterRequest
            {
                CharacterName = testCharName,
                CharacterSlot = nextSlot,
                BodyType = 0,
                Hairstyle = 1,
                HairColor = 2
            }.ToBytes());

            var dupNameRes = await WaitForPacketAsync<CreateCharacterResponse>(charCreateStream, charCreateBuffer, "Step4c-DuplicateName");
            Log(dupNameRes.ResultStatus == CharOperationStatusEnum.NAME_ALREADY_EXISTS ? "PASS" : "FAIL",
                $"4c. Duplicate name check -> Expected={CharOperationStatusEnum.NAME_ALREADY_EXISTS}, Actual={dupNameRes.ResultStatus}");

            // 4d. Occupied Slot Check with a new name (Expect SLOT_ALREADY_OCCUPIED)
            string otherName = $"Other_{Random.Shared.Next(100, 999)}";
            Log("CREATE", $"4d. Sending occupied slot CreateCharacterRequest -> Name='{otherName}', Slot={targetSlot}");
            await charCreateStream.WriteAsync(new CreateCharacterRequest
            {
                CharacterName = otherName,
                CharacterSlot = targetSlot,
                BodyType = 0,
                Hairstyle = 1,
                HairColor = 2
            }.ToBytes());

            var dupSlotRes = await WaitForPacketAsync<CreateCharacterResponse>(charCreateStream, charCreateBuffer, "Step4d-OccupiedSlot");
            Log(dupSlotRes.ResultStatus == CharOperationStatusEnum.SLOT_ALREADY_OCCUPIED ? "PASS" : "FAIL",
                $"4d. Occupied slot check -> Expected={CharOperationStatusEnum.SLOT_ALREADY_OCCUPIED}, Actual={dupSlotRes.ResultStatus}");

            charCreateClient.Client.Shutdown(SocketShutdown.Send);
            Log("CREATE", "Sent TCP FIN to CharServer.");
        }

        // 4e. Re-fetch character list via a fresh login ticket to verify persistence
        Log("VERIFY", "4e. Re-fetching character list via fresh login ticket to verify persistence...");
        var verifyLoginRes = await LoginAsync("arthur", "1234", "Step4e-VerifyLogin");
        using (var verifyClient = new TcpClient())
        {
            await verifyClient.ConnectAsync(verifyLoginRes.CharServerIp, verifyLoginRes.CharServerPort);
            using NetworkStream verifyStream = verifyClient.GetStream();
            var verifyBuffer = new PacketStreamBuffer(clientRegistry);

            await verifyStream.WriteAsync(new CharConnectRequest
            {
                AccountId = verifyLoginRes.AccountId,
                LoginId1 = verifyLoginRes.LoginId1,
                LoginId2 = verifyLoginRes.LoginId2
            }.ToBytes());

            var updatedCharRes = await WaitForPacketAsync<CharConnectResponse>(verifyStream, verifyBuffer, "Step4e-VerifySlots");
            var createdSlot = updatedCharRes.CharacterSlots.Items[targetSlot];

            if (createdSlot?.CharData != null && createdSlot.CharData.Name == testCharName)
            {
                Log("PASS", $"4e. Verified '{createdSlot.CharData.Name}' persisted in Slot [{targetSlot}] (Lv.{createdSlot.CharData.BaseLevel} | Job:{createdSlot.CharData.JobId} | Map:{createdSlot.CharData.LastMap})!");
            }
            else
            {
                Log("FAIL", $"4e. Character '{testCharName}' not found in Slot [{targetSlot}]. Actual slot state: IsEmpty={createdSlot?.IsEmpty}, CharName='{createdSlot?.CharData?.Name ?? "null"}'");
            }

            verifyClient.Client.Shutdown(SocketShutdown.Send);
        }
    }
}
catch (Exception ex)
{
    Log("FAIL", $"Step 4 exception: {ex}");
}

// =========================================================================
// Step 5: Select Character & Verify MapServer Handoff
// =========================================================================
Console.WriteLine("\n==================== STEP 5: Select Character -> MapServer Handoff ====================");
try
{
    var selectLoginRes = await LoginAsync("arthur", "1234", "Step5-Login");
    if (!selectLoginRes.Success)
    {
        Log("FAIL", "Step 5 aborted: Fresh login failed.");
    }
    else
    {
        SelectCharacterResponse? selectRes = null;

        using (var selectClient = new TcpClient())
        {
            Log("SELECT", $"Connecting to CharServer {selectLoginRes.CharServerIp}:{selectLoginRes.CharServerPort}...");
            await selectClient.ConnectAsync(selectLoginRes.CharServerIp, selectLoginRes.CharServerPort);
            using NetworkStream selectStream = selectClient.GetStream();
            var selectBuffer = new PacketStreamBuffer(clientRegistry);

            // 5a. Authenticate session on CharServer & fetch character slots
            Log("SELECT", "5a. Authenticating CharServer session...");
            await selectStream.WriteAsync(new CharConnectRequest
            {
                AccountId = selectLoginRes.AccountId,
                LoginId1 = selectLoginRes.LoginId1,
                LoginId2 = selectLoginRes.LoginId2
            }.ToBytes());

            var charSlotsRes = await WaitForPacketAsync<CharConnectResponse>(selectStream, selectBuffer, "Step5a-FetchSlots");
            var slots = charSlotsRes.CharacterSlots.Items;

            byte selectedSlotIndex = 0;
            CharSlotInfo? occupiedSlot = null;

            for (byte i = 0; i < slots.Count; i++)
            {
                var slot = slots[i];
                if (slot != null && !slot.IsEmpty && slot.CharData != null)
                {
                    selectedSlotIndex = i;
                    occupiedSlot = slot;
                    break;
                }
            }

            if (occupiedSlot == null || occupiedSlot.CharData == null)
            {
                Log("FAIL", "5a. No occupied character slot found to select.");
            }
            else
            {
                // Note: Adjust .CharacterId below if your CharData model names the property .Id
                uint selectedCharId = Convert.ToUInt32(occupiedSlot.CharData.CharId);

                // 5b. Send SelectCharacterRequest
                Log("SELECT", $"5b. Selecting '{occupiedSlot.CharData.Name}' (CharId={selectedCharId}, Slot={selectedSlotIndex}, LoginId1={selectLoginRes.LoginId1})...");
                var selectReqBytes = new SelectCharacterRequest
                {
                    LoginId1 = selectLoginRes.LoginId1.ToString(),
                    CharacterId = selectedCharId,
                    SlotId = selectedSlotIndex
                }.ToBytes();

                await selectStream.WriteAsync(selectReqBytes);

                selectRes = await WaitForPacketAsync<SelectCharacterResponse>(selectStream, selectBuffer, "Step5b-SelectChar");
                Log("SELECT", $"5b. SelectCharacterResponse -> Success={selectRes.Success}, AccountId={selectRes.AccountId}, LoginId1={selectRes.LoginId1}, MapServer={selectRes.CharServerIp}:{selectRes.CharServerPort}");

                bool handoffValid =
                    selectRes.Success &&
                    selectRes.AccountId == selectLoginRes.AccountId &&
                    selectRes.LoginId1 == selectLoginRes.LoginId1 &&
                    !string.IsNullOrWhiteSpace(selectRes.CharServerIp) &&
                    selectRes.CharServerPort > 0;

                Log(handoffValid ? "PASS" : "FAIL",
                    handoffValid
                        ? $"5b. CharServer confirmed MapServer session and returned endpoint {selectRes.CharServerIp}:{selectRes.CharServerPort}."
                        : "5b. SelectCharacterResponse validation failed (check Success, AccountId, LoginId1, or MapServer endpoint).");
            }

            selectClient.Client.Shutdown(SocketShutdown.Send);
            Log("SELECT", "Sent TCP FIN to CharServer.");
        }

        // 5c. Verify MapServer TCP endpoint is reachable
        if (selectRes != null && selectRes.Success)
        {
            Log("MAP", $"5c. Testing TCP connection to MapServer at {selectRes.CharServerIp}:{selectRes.CharServerPort}...");
            using var mapClient = new TcpClient();
            await mapClient.ConnectAsync(selectRes.CharServerIp, selectRes.CharServerPort);
            Log("PASS", $"5c. Connected to MapServer at {selectRes.CharServerIp}:{selectRes.CharServerPort}!");
            mapClient.Client.Shutdown(SocketShutdown.Send);
            Log("MAP", "Sent TCP FIN to MapServer.");
        }
    }
}
catch (Exception ex)
{
    Log("FAIL", $"Step 5 exception: {ex}");
}

Console.WriteLine("\n==================== ALL STEPS FINISHED ====================");
Console.WriteLine("Press ENTER to exit...");
Console.ReadLine();