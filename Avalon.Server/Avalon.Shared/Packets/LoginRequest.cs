using Avalon.Shared.Packets.Enums;
using System;
using System.IO;

namespace Avalon.Shared.Packets
{
    public class LoginRequest : AvalonPacket
    {
        public override ushort PacketId => (ushort)PacketIdEnum.LoginRequest;

        public string Username { get; set; }
        public string Password { get; set; }

        public override void Deserialize(byte[] payload)
        {
            using var memoryStream = new MemoryStream(payload);
            using var reader = new BinaryReader(memoryStream);

            Username = reader.ReadString();
            Password = reader.ReadString();
        }

        protected override void WritePayload(BinaryWriter writer)
        {
            writer.Write(Username ??  string.Empty);
            writer.Write(Password ??  string.Empty);
        }
    }
}
