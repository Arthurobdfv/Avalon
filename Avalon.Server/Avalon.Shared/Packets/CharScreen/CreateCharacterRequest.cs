using Avalon.Shared.Packets.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using static Avalon.Shared.Utils.PacketHelpers;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CreateCharacterRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CreateCharacterRequest;
        public uint AccountId { get; set; }
        public ushort CharacterSlot { get; set; }
        public string CharacterName { get; set; }
        public byte BodyType { get; set; }
        public ushort Hairstyle { get; set; }
        public ushort HairColor { get; set; }

        public override void Deserialize(byte[] payload)
        {
            var data = FromBinary<CreateCharacterRequest>(payload, (binaryReader) =>
            {
                AccountId = binaryReader.ReadUInt32();
                CharacterSlot = binaryReader.ReadUInt16();
                CharacterName = binaryReader.ReadString();
                BodyType = binaryReader.ReadByte();
                Hairstyle = binaryReader.ReadByte();
                HairColor = binaryReader.ReadByte();
                return this;
            });
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(AccountId);
            writer.Write(CharacterSlot);
            writer.Write(CharacterName);
            writer.Write(BodyType);
            writer.Write(Hairstyle);
            writer.Write(HairColor);
        }
    }
}
