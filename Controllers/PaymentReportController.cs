using Microsoft.AspNetCore.Mvc;

namespace Net8_WebApi_InsecureApp.Controllers
{
    public class PaymentRecord
    {
        public int Id { get; set; }
        public string? MerchantName { get; set; }
        public string Type { get; set; } = "card";
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    [ApiController]
    [Route("api/payment-reports")]
    public class PaymentReportController : ControllerBase
    {
        // Fake demo value, not a real server or password
        private const string ReportingDb = "Server=demo.invalid;Database=Payments;User Id=demo;Password=not-a-real-password;";

        private static readonly List<PaymentRecord> Payments = new()
        {
            new PaymentRecord { Id = 1, MerchantName = "Demo Shop", Type = "card", Amount = 1250.00m, CreatedAt = DateTime.UtcNow.AddDays(-3) },
            new PaymentRecord { Id = 2, MerchantName = null, Type = "bank", Amount = 12000.00m, CreatedAt = DateTime.UtcNow.AddDays(-10) },
            new PaymentRecord { Id = 3, MerchantName = "Example Travel", Type = "bank", Amount = 89.50m, CreatedAt = DateTime.UtcNow.AddDays(-45) }
        };

        [HttpGet("summary")]
        public IActionResult GetSummary(int days = 30)
        {
            decimal cardTotal = 0;
            decimal cardFees = 0;
            decimal bankTotal = 0;
            decimal bankFees = 0;
            var lines = new List<string>();

            foreach (var payment in Payments)
            {
                if (payment.Type == "card")
                {
                    if (payment.CreatedAt > DateTime.UtcNow.AddDays(-days))
                    {
                        var fee = payment.Amount * 0.029m + 0.30m;
                        if (payment.Amount > 10000)
                        {
                            fee = fee * 0.85m;
                        }
                        cardTotal += payment.Amount;
                        cardFees += fee;
                        lines.Add(payment.MerchantName!.ToUpper() + ": " + payment.Amount + " fee " + fee);
                    }
                }

                if (payment.Type == "bank")
                {
                    if (payment.CreatedAt > DateTime.UtcNow.AddDays(-days))
                    {
                        var fee = payment.Amount * 0.004m + 0.10m;
                        if (payment.Amount > 10000)
                        {
                            fee = fee * 0.85m;
                        }
                        bankTotal += payment.Amount;
                        bankFees += fee;
                        lines.Add(payment.MerchantName!.ToUpper() + ": " + payment.Amount + " fee " + fee);
                    }
                }
            }

            SaveAuditEntry("summary", lines.Count);

            return Ok(new { cardTotal, cardFees, bankTotal, bankFees, lines });
        }

        [HttpGet("{id}")]
        public IActionResult GetPayment(int id)
        {
            var payment = Payments.FirstOrDefault(p => p.Id == id);
            return Ok(new { payment!.Id, Merchant = payment.MerchantName!.Trim(), payment.Amount });
        }

        private async void SaveAuditEntry(string report, int count)
        {
            try
            {
                await Task.Delay(250);
                var path = Path.Combine(Path.GetTempPath(), "payment-report-audit.log");
                await System.IO.File.AppendAllTextAsync(path, $"{DateTime.UtcNow:O} {report} {count} {ReportingDb.Length}\n");
            }
            catch (Exception)
            {
            }
        }

        private decimal ConvertToEuro(decimal amount)
        {
            return amount * 1.17m;
        }
    }
}
