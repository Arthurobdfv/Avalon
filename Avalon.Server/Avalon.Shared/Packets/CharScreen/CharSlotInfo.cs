using Avalon.Shared.Utils;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CharSlotInfo : IBinarySerializable
    {
        public bool IsEmpty => CharData == null;
        public CharacterSummaryDto CharData { get; set; } = null;

        public void Serialize(BinaryWriter writer)
        {
            writer.Write(IsEmpty);

            if (!IsEmpty)
            {
                CharData.Serialize(writer);
            }
        }

        public void Deserialize(BinaryReader reader)
        {
            bool isEmpty = reader.ReadBoolean();

            if (isEmpty)
            {
                CharData = null;
            }
            else
            {
                CharData = new CharacterSummaryDto();
                CharData.Deserialize(reader);
            }
        }
    }
}
