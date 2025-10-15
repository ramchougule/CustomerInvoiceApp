namespace CustomerInvoiceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string jsonFilePath = args.Length > 0 ? args[0] : "usage-data.json";

            var inputLoader = new InputLoader();
            var invoiceCalculator = new InvoiceCalculator();
            var invoicePrinter = new InvoicePrinter();

            var customerUsages = inputLoader.LoadCustomerUsages(jsonFilePath);

            foreach (var usage in customerUsages)
            {
                if (!usage.IsValid)
                {
                    Console.WriteLine($"Skipped invalid entry: Missing or invalid fields for CustomerId: {usage.CustomerId ?? "Unknown"}");
                    continue;
                }

                var invoice = invoiceCalculator.CalculateInvoice(usage);
                invoicePrinter.PrintInvoice(invoice);
            }

            Console.WriteLine("Process Completed");
        }
    }
}