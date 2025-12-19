using InvoiceAgenticAI.Models;

namespace InvoiceAgenticAI.Agents
{
    public class ConfidenceAgent
    {
        public double Calculate(InvoiceDynamic inv, List<string> fields)
        {
            double score = 100;

            if (fields.Contains("InvoiceNumber") && string.IsNullOrEmpty(inv.InvoiceNumber)) score -= 25;
            if (fields.Contains("InvoiceDate") && inv.InvoiceDate == null) score -= 25;
            if (fields.Contains("TotalAmount") && inv.TotalAmount <= 0) score -= 25;
            if (fields.Contains("Items") && (inv.Items == null || !inv.Items.Any())) score -= 25;

            return score;
        }
    }
}
