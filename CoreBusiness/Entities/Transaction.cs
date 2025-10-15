namespace CoreBusiness.Model;

public class Transaction
{
    public int TransactionId { get; set; }

    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;

    public int ProductId { get; set; }

    public string ProductName { get; set; } = ""; // in case product name changes

    public double Price { get; set; }

    public int BeforeQuantity { get; set; }

    public int SoldQuantity { get; set; }

    public string CashierName { get; set; } = "";
}
