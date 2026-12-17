using System.IO;
using System.Runtime.Serialization.Json;

namespace Avalon.Shared.Packets
{
    public abstract class AvalonPacket
    {
        public abstract ushort PacketId { get; }
        public virtual int ExpectedLength => -1;

        protected abstract void WritePayload(BinaryWriter writer);
        public abstract void Deserialize(byte[] payload);

        public byte[] ToBytes()
        {
            using var memoryStream = new MemoryStream();
            using var writer = new BinaryWriter(memoryStream);

            writer.Write(PacketId);

            if (ExpectedLength > 0)
            {
                WritePayload(writer);
            }
            else
            {
                long lengthPosition = memoryStream.Position;
                writer.Write(0);

                long payloadStart = memoryStream.Position;
                WritePayload(writer);
                int payloadLength = (int)(memoryStream.Position - payloadStart);

                memoryStream.Position = lengthPosition;
                writer.Write(payloadLength);
            }

            return memoryStream.ToArray();
        }
    }
}
