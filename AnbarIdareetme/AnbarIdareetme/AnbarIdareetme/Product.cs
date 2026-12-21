namespace AnbarIdareetme;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Unit { get; set; } = "";
    public string Location { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal MinQuantity { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public string Supplier { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTime AddedDate { get; set; } = DateTime.Now;

    public decimal TotalValue => Quantity * PurchasePrice;

    public string Status
    {
        get
        {
            if (Quantity <= 0) return "Bitib";
            if (Quantity <= MinQuantity) return "Az qalıb";
            return "Normal";
        }
    }
}
