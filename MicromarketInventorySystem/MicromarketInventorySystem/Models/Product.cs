namespace MicromarketInventorySystem.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Brand { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string SKU { get; set; } = string.Empty;

        public int DefaultMax {  get; set; }

        public int DefaultMin { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
