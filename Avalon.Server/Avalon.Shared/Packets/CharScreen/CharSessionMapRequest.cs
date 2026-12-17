using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Utils;
using System.IO;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CharSessionMapRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CharSessionMapRequest;

        public uint AccountId { get; set; }
        public uint CharacterId { get; set; }
        public string LoginId1 { get; set; }

        public override void Deserialize(byte[] payload)
        {
            PacketHelpers.FromBinary(payload, (br) =>
            {
                AccountId = br.ReadUInt32();
                CharacterId = br.ReadUInt32();
                LoginId1 = br.ReadString();
                return this;
            });
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(AccountId);
            writer.Write(CharacterId);
            writer.Write(LoginId1);
        }
    }
}
