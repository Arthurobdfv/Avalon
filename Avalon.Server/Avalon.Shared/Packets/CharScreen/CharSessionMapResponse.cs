using Avalon.Shared.Packets.Enums;
using Avalon.Shared.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CharSessionMapResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CharSessionMapResponse;

        public bool IsSessionCreated { get; set; }
        public uint AccountId { get; set;  }

        public override void Deserialize(byte[] payload)
        {
            PacketHelpers.FromBinary(payload, (br) =>
            {
                IsSessionCreated = br.ReadBoolean();
                AccountId = br.ReadUInt32();
                return this;
            });
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(IsSessionCreated);
            writer.Write(AccountId);
        }
    }
}
