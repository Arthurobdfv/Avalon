using Avalon.Shared.Packets.CharScreen;
using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Utils;
using System.IO;

namespace Avalon.Shared.Packets.LoginFlow
{
    public class CharConnectResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CharConnectResponse;

        public BinarySerializableCollection<CharSlotInfo> CharacterSlots { get; set; } = new BinarySerializableCollection<CharSlotInfo>();

        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);
            CharacterSlots.Deserialize(reader);
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            CharacterSlots.Serialize(writer);
        }
    }
}
