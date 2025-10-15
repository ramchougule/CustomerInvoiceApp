using System.Text.Json;

namespace CustomerInvoiceApp
{
    public class InputLoader
    {
        public List<CustomerUsage> LoadCustomerUsages(string filePath)
        {
            var usages = new List<CustomerUsage>();

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: File not found - {filePath}");
                return usages;
            }

            string json = File.ReadAllText(filePath);

            try
            {
                var jsonOptions = new JsonSerializerOptions { AllowTrailingCommas = true };
                var entries = JsonSerializer.Deserialize<List<JsonElement>>(json, jsonOptions);

                foreach (var entry in entries)
                {
                    var usage = new CustomerUsage();

                    try
                    {
                        usage.CustomerId = entry.GetProperty("CustomerId").GetString();
                        usage.API_Calls = entry.GetProperty("API_Calls").GetInt32();
                        usage.Storage_GB = entry.GetProperty("Storage_GB").GetDouble();
                        usage.Compute_Minutes = entry.GetProperty("Compute_Minutes").GetInt32();

                        if (string.IsNullOrWhiteSpace(usage.CustomerId))
                        {
                            usage.IsValid = false;
                        }
                    }
                    catch
                    {
                        usage.IsValid = false;
                        usage.CustomerId = entry.TryGetProperty("CustomerId", out var cId) ? cId.GetString() : null;
                    }

                    usages.Add(usage);
                }
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Failed to parse JSON: {ex.Message}");
            }

            return usages;
        }
    }
}