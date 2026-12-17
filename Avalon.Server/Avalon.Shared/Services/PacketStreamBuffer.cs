using Avalon.Shared.Packets;
using System;

namespace Avalon.Shared.Services
{
    public class PacketStreamBuffer
    {
        private readonly byte[] _buffer;
        private int _bytesInBuffer;
        private readonly LocalPacketRegistry _localRegistry;

        public PacketStreamBuffer(LocalPacketRegistry localRegistry = null, int capacity = 8192)
        {
            _localRegistry = localRegistry;
            _buffer = new byte[capacity];
            _bytesInBuffer = 0;
        }

        public bool TryReadPacket(out AvalonPacket packet)
        {
            packet = null;

            // 1. Need at least 2 bytes to read the PacketId
            if (_bytesInBuffer < sizeof(ushort))
            {
                return false;
            }

            int readIdx = 0;
            ushort packetId = BitConverter.ToUInt16(_buffer, readIdx);
            readIdx += sizeof(ushort);

            int payloadLength;

            // 2. Check _localRegistry first (if provided), otherwise fall back to static PacketRegistry
            var packetLengths = _localRegistry != null
                ? _localRegistry.PacketLengths
                : PacketRegistry.PacketLengths;

            if (packetLengths.TryGetValue(packetId, out int fixedLength))
            {
                payloadLength = fixedLength;
            }
            else
            {
                // Variable-length packet: wait until the 4-byte length header has arrived
                if (_bytesInBuffer < readIdx + sizeof(int))
                {
                    return false;
                }

                payloadLength = BitConverter.ToInt32(_buffer, readIdx);
                readIdx += sizeof(int);
            }

            // 3. Wait until the entire payload has arrived
            int totalPacketBytes = readIdx + payloadLength;
            if (_bytesInBuffer < totalPacketBytes)
            {
                return false;
            }

            // 4. Slice out the payload bytes
            byte[] payload = new byte[payloadLength];
            Buffer.BlockCopy(_buffer, readIdx, payload, 0, payloadLength);

            // 5. Shift any remaining unread bytes back to index 0
            int remainingBytes = _bytesInBuffer - totalPacketBytes;
            if (remainingBytes > 0)
            {
                Buffer.BlockCopy(_buffer, totalPacketBytes, _buffer, 0, remainingBytes);
            }
            _bytesInBuffer = remainingBytes;

            // 6. Hydrate the strongly-typed AvalonPacket from the active registry
            bool created = _localRegistry != null
                ? _localRegistry.TryCreatePacket(packetId, payload, out packet)
                : PacketRegistry.TryCreatePacket(packetId, payload, out packet);

            if (!created)
            {
                throw new InvalidOperationException($"Unknown PacketId received: 0x{packetId:X4}");
            }

            return true;
        }

        public void PushBytes(byte[] chunk, int bytesRead)
        {
            if (bytesRead <= 0)
            {
                return;
            }

            if (_bytesInBuffer + bytesRead > _buffer.Length)
            {
                throw new InvalidOperationException(
                    $"PacketStreamBuffer overflow: attempted to push {bytesRead} bytes into {_buffer.Length - _bytesInBuffer} remaining space.");
            }

            Buffer.BlockCopy(chunk, 0, _buffer, _bytesInBuffer, bytesRead);
            _bytesInBuffer += bytesRead;
        }
    }
}