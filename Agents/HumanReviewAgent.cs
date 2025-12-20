namespace InvoiceAgenticAI.Agents
{
    public class HumanReviewAgent
    {
        public string Decide(double confidence)
        => confidence < 90 ? "PendingHumanReview" : "AutoApproved";
    }
}
