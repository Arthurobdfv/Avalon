using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Avalon.Shared.Utils
{
    public class BinarySerializableCollection<T> : IBinarySerializable
            where T : class, IBinarySerializable, new()
    {
        public List<T?> Items { get; set; } = new List<T?>();

        public void Serialize(BinaryWriter writer)
        {
            writer.Write((ushort)Items.Count);

            foreach (var item in Items)
            {
                bool hasValue = item != null;
                writer.Write(hasValue);

                if (hasValue)
                {
                    item!.Serialize(writer);
                }
            }
        }

        public void Deserialize(BinaryReader reader)
        {
            ushort count = reader.ReadUInt16();
            Items = new List<T?>(count);

            for (int i = 0; i < count; i++)
            {
                bool hasValue = reader.ReadBoolean();
                if (hasValue)
                {
                    var item = new T();
                    item.Deserialize(reader);
                    Items.Add(item);
                }
                else
                {
                    Items.Add(null);
                }
            }
        }
    }
}
