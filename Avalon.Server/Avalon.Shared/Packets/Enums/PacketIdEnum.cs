namespace Avalon.Shared.Packets.Enums
{
    public enum PacketIdEnum : ushort
    {
        LoginRequest = 0,
        LoginResponse = 1,

        CharConnectResponse = 2,
        CharSelectRequest = 3,
        MapServerIndo = 4,

        VerifySessionResponse = 5,
        VerifySessionRequest = 6,

        CharConnectRequest = 7,

        CreateCharacterRequest = 8,
        CreateCharacterResponse = 9,
        SelectCharacterRequest = 10,
        SelectCharacterResponse = 11,
        CharSessionMapRequest = 12,
        CharSessionMapResponse = 13,
    }
}
