using Newtonsoft.Json.Linq;

namespace InvoiceAgenticAI.Models
{
    public class DynamicInvoiceResult
    {
        public JObject FieldSelectionVm { get; set; } = new();
        public double Confidence { get; set; }
    }
}
