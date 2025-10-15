namespace CustomerInvoiceApp
{
    public class InvoicePrinter
    {
        public void PrintInvoice(Invoice invoice)
        {
            Console.WriteLine($"Invoice for Customer: {invoice.CustomerId}");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"API Calls -> ${invoice.ApiCost:F2}");
            Console.WriteLine($"Storage -> ${invoice.StorageCost:F2}");
            Console.WriteLine($"Compute Time -> ${invoice.ComputeCost:F2}");
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Total Due: ${(invoice.ApiCost+invoice.StorageCost+invoice.ComputeCost):F2}");
            Console.WriteLine();
        }
    }
}