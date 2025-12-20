namespace InvoiceAgenticAI.Models
{
    public class FieldSelectionVm
    {
        public int invoice_number { get; set; }
        public string Date { get; set; } = string.Empty;
        public string Total { get; set; } = string.Empty;
        // public bool Items { get; set; }
    }
}
