namespace InvoiceAgenticAI.Agents
{
    public static class RetryAgent
    {
        public static async Task<T> ExecuteAsync<T>(
            Func<Task<T>> action,
            int maxRetries = 2)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    return await action();
                }
                catch when (attempt < maxRetries)
                {
                    await Task.Delay(500);
                }
            }

            throw new Exception("RetryAgent failed after max retries");
        }
    }


    //public class RetryAgent
    //{
    //    private readonly int _maxRetries;
    //    private readonly int _delayMilliseconds;

    //    public RetryAgent(int maxRetries = 3, int delayMilliseconds = 1000)
    //    {
    //        _maxRetries = maxRetries;
    //        _delayMilliseconds = delayMilliseconds;
    //    }

    //    public async Task<T> ExecuteAsync<T>(Func<Task<T>> action)
    //    {
    //        Exception lastException = null;

    //        for (int attempt = 1; attempt <= _maxRetries; attempt++)
    //        {
    //            try
    //            {
    //                return await action();
    //            }
    //            catch (Exception ex)
    //            {
    //                lastException = ex;

    //                if (attempt == _maxRetries)
    //                    break;

    //                await Task.Delay(_delayMilliseconds);
    //            }
    //        }

    //        throw new Exception(
    //            $"RetryAgent failed after {_maxRetries} attempts",
    //            lastException
    //        );
    //    }
    //}
}
