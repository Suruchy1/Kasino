
namespace Kasino.Domain.Entities
{
    public class SlotMachineSetting
    {
        public int SettingId { get; set; }
        public decimal SpinCost { get; set; }
        public decimal NoBonusProbability { get; set; }
    }

    public class SlotGame
    {
        public int GameId { get; set; }
        public int UserId { get; set; }
        public DateTime PlayedAt { get; set; }
        public string Result { get; set; } = string.Empty;
        public int? BonusId { get; set; }
        public decimal SpinCost { get; set; }
    }
}
