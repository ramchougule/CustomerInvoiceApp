namespace CustomerInvoiceApp
{
    public class CustomerUsage
    {
        public string? CustomerId { get; set; }
        public int API_Calls { get; set; }
        public double Storage_GB { get; set; }
        public int Compute_Minutes { get; set; }
        public bool IsValid { get; set; } = true;
    }

    public class Invoice
    {
        public string CustomerId { get; set; } = string.Empty;
        public double ApiCost { get; set; }
        public double StorageCost { get; set; }
        public double ComputeCost { get; set; }
    }
}