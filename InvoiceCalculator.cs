namespace CustomerInvoiceApp
{
    public class InvoiceCalculator
    {
        private const double API_RATE_BELOW_10000 = 0.01;
        private const double API_RATE_ABOVE_10000 = 0.008;
        private const double STORAGE_RATE_PER_GB = 0.25;
        private const double COMPUTE_RATE_PER_MINUTE = 0.05;

        public Invoice CalculateInvoice(CustomerUsage usage)
        {
            double apiCost = usage.API_Calls <= 10000
                ? usage.API_Calls * API_RATE_BELOW_10000
                : 10000 * API_RATE_BELOW_10000 + (usage.API_Calls - 10000) * API_RATE_ABOVE_10000;

            double storageCost = usage.Storage_GB * STORAGE_RATE_PER_GB;
            double computeCost = usage.Compute_Minutes * COMPUTE_RATE_PER_MINUTE;

            return new Invoice
            {
                CustomerId = usage.CustomerId ?? "Unknown",
                ApiCost = apiCost,
                StorageCost = storageCost,
                ComputeCost = computeCost
            };
        }
    }
}