using Avalon.Shared.Packets.Enums;
using System.IO;

namespace Avalon.Shared.Packets.LoginFlow
{
    public class VerifySessionResponse : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.VerifySessionResponse;

        public bool IsValidSession { get; set;  }
        public int RequestedAccountId { get; set;  }

        public override int ExpectedLength => sizeof(bool) + sizeof(int);

        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);
            IsValidSession = reader.ReadBoolean();
            RequestedAccountId = reader.ReadInt32();
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(IsValidSession);
            writer.Write(RequestedAccountId);
        }
    }
}
