namespace AsyncAwaitSample;

public class TransferService
{
    // void, int => async Task, async Task<int>
    // Method will have at least TransferRequest/TransferResponse
    public async Task<TransferResponse> Execute(TransferRequest request)
    {
        // Validate the request
        if (request.Amount <= 0)
        {
            return new TransferResponse(false, $"Request Id : {request.RequestId}, Amount must be greater than zero.");
        }

        // Perform the transfer logic here

        await Task.Delay(Random.Shared.Next(3000, 5000)); // Simulate some async operation

        Console.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff tt")} | Request Id : {request.RequestId}, Transferring {request.Amount} from {request.FromMobileNo} to {request.ToMobileNo}");

        await Task.Delay(Random.Shared.Next(2000, 6000)); // Simulate some async operation

        var response = new TransferResponse(true, $"Request Id : {request.RequestId}, Transfer successful.");

        Console.WriteLine($"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ffff tt")} | Request Id : {request.RequestId}, Transfer completed successfully.");

        return response;
    }
}
