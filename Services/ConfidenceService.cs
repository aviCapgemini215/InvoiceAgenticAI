using InvoiceAgenticAI.Models;

namespace InvoiceAgenticAI.Services
{
    public static class ConfidenceService
    {
        public static bool NeedsHumanReview(DynamicInvoiceResult result)
        {
            if (result.Confidence < 0.90)
                return true;

            if (!result.FieldSelectionVm.ContainsKey("invoice_number"))
                return true;

            return false;
        }
    }

}
