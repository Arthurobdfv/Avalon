namespace Avalon.Shared.Models
{
    public class Character
    {
        public uint CharacterId { get; set; }
        public uint AccountId { get; set; }
        public byte SlotNumber { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Job { get; set; }
        public int BaseLevel { get; set; } = 1;
        public int JobLevel { get; set; } = 1;
        public uint Zeny { get; set; }
        public string Map { get; set; } = "Tutorial";
        public short X { get; set; } = 50;
        public short Y { get; set; } = 50;
        public byte BodyType { get; set; }
        public ushort Hairstyle { get; set; }
        public ushort HairColor { get; set; }
    }
}
