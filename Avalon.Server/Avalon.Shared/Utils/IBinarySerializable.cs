using System.IO;

namespace Avalon.Shared.Utils
{
    public interface IBinarySerializable
    {
        public void Deserialize(BinaryReader reader);
        public void Serialize(BinaryWriter writer);
    }
}
