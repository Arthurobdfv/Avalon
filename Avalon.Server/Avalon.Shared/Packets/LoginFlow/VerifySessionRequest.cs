using Avalon.Shared.Packets.Enums;
using System;
using System.IO;

namespace Avalon.Shared.Packets.LoginFlow
{
    public class VerifySessionRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.VerifySessionRequest;

        public int AccountId { get; set; } = -1;
        public int LoginId1 { get; set; } = -1;
        public int LoginId2 { get; set; } = -1;

        public override int ExpectedLength => 3*sizeof(int);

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
