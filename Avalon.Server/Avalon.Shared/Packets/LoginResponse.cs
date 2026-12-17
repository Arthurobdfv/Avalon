using Avalon.Shared.Packets.Enums;
using System.IO;

namespace Avalon.Shared.Packets
{
    public class LoginResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.LoginResponse;

        public bool Success { get; set; } = false;
        public int AccountId { get; set; } = -1;
        public int LoginId1 { get; set; } = -1;
        public int LoginId2 { get; set; } = -1;
        public string CharServerIp { get; set; } = string.Empty;
        public int CharServerPort { get; set; } = -1;
        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);

            Success = reader.ReadBoolean();
            AccountId = reader.ReadInt32();
            LoginId1 = reader.ReadInt32();
            LoginId2 = reader.ReadInt32();
            CharServerIp = reader.ReadString();
            CharServerPort = reader.ReadInt32();
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(Success);
            writer.Write(AccountId);
            writer.Write(LoginId1);
            writer.Write(LoginId2);
            writer.Write(CharServerIp);
            writer.Write(CharServerPort);
        }
    }
}
