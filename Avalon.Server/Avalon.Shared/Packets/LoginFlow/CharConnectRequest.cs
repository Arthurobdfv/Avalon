using Avalon.Shared.Packets.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Avalon.Shared.Packets.LoginFlow
{
    public class CharConnectRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.CharConnectRequest;
        public int AccountId { get; set; } = -1;
        public int LoginId1 { get; set; } = -1;
        public int LoginId2 { get; set; } = -1;

        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);
            AccountId = reader.ReadInt32();
            LoginId1 = reader.ReadInt32();
            LoginId2 = reader.ReadInt32();
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(AccountId);
            writer.Write(LoginId1);
            writer.Write(LoginId2);
        }
    }
}
