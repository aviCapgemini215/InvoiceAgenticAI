namespace InvoiceAgenticAI.Models
{
    public class InvoiceDynamic
    {
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public decimal? TotalAmount { get; set; }
        public List<InvoiceItem> Items { get; set; }
    }
}
