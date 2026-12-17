using Avalon.Shared.Models;
using Avalon.Shared.Utils;
using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Avalon.Shared.Packets.CharScreen
{
    public class CharacterSummaryDto : IBinarySerializable
    {
        public int CharId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int BaseLevel { get; set; }
        public int JobId { get; set; }
        public int HairStyle { get; set; }
        public int HairColor { get; set; }
        public string LastMap { get; set; } = string.Empty;

        public void Serialize(BinaryWriter writer)
        {
            writer.Write(CharId);
            writer.Write(Name ?? string.Empty);
            writer.Write(BaseLevel);
            writer.Write(JobId);
            writer.Write(HairStyle);
            writer.Write(HairColor);
            writer.Write(LastMap ?? string.Empty);
        }

        public void Deserialize(BinaryReader reader)
        {
            CharId = reader.ReadInt32();
            Name = reader.ReadString();
            BaseLevel = reader.ReadInt32();
            JobId = reader.ReadInt32();
            HairStyle = reader.ReadInt32();
            HairColor = reader.ReadInt32();
            LastMap = reader.ReadString();
        }

        public static CharacterSummaryDto FromCharacter(Character character)
        {
            var dto = new CharacterSummaryDto()
            {
                CharId = Convert.ToInt32(character.CharacterId),
                Name = character.Name,
                BaseLevel = character.BaseLevel,
                HairColor = character.HairColor,
                HairStyle = character.Hairstyle,
                JobId = character.Job,
                LastMap = character.Map
            };
            return dto;
        }
    }
}
