namespace InvoiceAgenticAI.Models
{
    public class InvoiceDocument
    {
        public int Id { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public double ConfidenceScore { get; set; }
        public string ReviewStatus { get; set; }
        public string RequiredFields { get; set; }
        public string InvoiceJson { get; set; }
    }
}
