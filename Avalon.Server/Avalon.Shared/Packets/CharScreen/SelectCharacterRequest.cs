using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Utils;
using System.IO;

namespace Avalon.Shared.Packets.CharScreen
{
    public class SelectCharacterRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.SelectCharacterRequest;

        public string LoginId1 {  get; set; } = string.Empty;
        public uint CharacterId { get; set; }
        public byte SlotId { get; set; }

        public override void Deserialize(byte[] payload)
        {
            PacketHelpers.FromBinary(payload, (br) =>
            {
                LoginId1 = br.ReadString();
                CharacterId = br.ReadUInt32();
                SlotId = br.ReadByte();
                return this;
            });
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(LoginId1);
            writer.Write(CharacterId);
            writer.Write(SlotId);
        }
    }
}
