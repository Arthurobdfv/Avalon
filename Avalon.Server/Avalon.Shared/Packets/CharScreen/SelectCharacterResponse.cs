using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Utils;
using System.IO;

namespace Avalon.Shared.Packets.CharScreen
{
    public class SelectCharacterResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.SelectCharacterResponse;
        public bool Success { get; set; } = false;
        public int AccountId { get; set; } = -1;
        public int LoginId1 { get; set; } = -1;
        public string CharServerIp { get; set; } = string.Empty;
        public int CharServerPort { get; set; } = -1;


        public override void Deserialize(byte[] payload)
        {
            PacketHelpers.FromBinary(payload, (br) =>
            {
                Success = br.ReadBoolean();
                AccountId = br.ReadInt32();
                LoginId1 = br.ReadInt32();
                CharServerIp = br.ReadString();
                CharServerPort = br.ReadInt32();
                return this;
            });
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(Success);
            writer.Write(AccountId);
            writer.Write(LoginId1);
            writer.Write(CharServerIp);
            writer.Write(CharServerPort);
        }
    }
}
