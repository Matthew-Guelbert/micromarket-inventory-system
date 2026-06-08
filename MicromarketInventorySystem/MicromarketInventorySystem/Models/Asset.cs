namespace MicromarketInventorySystem.Models
{
    public class Asset
    {
        public int Id { get; set; }

        public string Label { get; set; } = string.Empty;

        public string AssetType { get; set; } = string.Empty;

        public int LocationId { get; set; }
    }
}
