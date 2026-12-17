using Avalon.Shared.Packets.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CreateCharacterResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CreateCharacterResponse;

        public CharOperationStatusEnum ResultStatus { get; set; }

        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);
            ResultStatus = (CharOperationStatusEnum)reader.ReadUInt16();
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write((ushort)ResultStatus);
        }
    }
}
