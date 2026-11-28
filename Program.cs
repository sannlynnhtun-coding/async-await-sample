Console.WriteLine("Hello, World!");

TransferRequest request1 = new TransferRequest
{
    RequestId = 1,
    FromMobileNo = "1234567890", // Sann Lynn Htun -10,000
    ToMobileNo = "0987654321", // Jue Jue +10,000
    Amount = 10000m
};

TransferRequest request2 = new TransferRequest
{
    RequestId = 2,
    FromMobileNo = "1234567890", // Sann Lynn Htun -10,000
    ToMobileNo = "0987654321", // Jue Jue +10,000
    Amount = 20000m
};

TransferService service = new TransferService();
var taskNo1 = service.Execute(request1);
var taskNo2 = service.Execute(request2);











Console.ReadLine();

HttpClient client = new HttpClient();
// 5 sec
var httpResponse = client.GetAsync("https://fake-birds-apis.vercel.app/api/v1/birds"); // 3sec

// 3 sec
var response1 = await service.Execute(request1);
// 3 sec
var response2 = await service.Execute(request2);

var task1 = service.Execute(request1); // 3 sec
var task2 = service.Execute(request2); // 5 sec

var birdsResponse = await httpResponse;
if(birdsResponse.IsSuccessStatusCode)
{
    var birdsData = await birdsResponse.Content.ReadAsStringAsync();
    Console.WriteLine($"Birds API Response: {birdsData}");
}
else
{
    Console.WriteLine($"Failed to fetch birds data. Status Code: {birdsResponse.StatusCode}");
}

//await Task.WhenAll(task1, task2); // 5 sec

//if(task1.Result.IsSuccess)
//{
//    Console.WriteLine(task1.Result.Message);
//}
//else
//{
//    Console.WriteLine(task1.Result.Message);
//}

//if (task2.Result.IsSuccess)
//{
//    Console.WriteLine(task2.Result.Message);
//}
//else
//{
//    Console.WriteLine(task2.Result.Message);
//}

Console.WriteLine($"Final Message");

//Console.WriteLine(result.Message);

Console.ReadLine();

public class TransferRequest
{
    public int RequestId { get; set; }
    public string FromMobileNo { get; set; }
    public string ToMobileNo { get; set; }
    public decimal Amount { get; set; }
}

public class TransferResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }

    public TransferResponse() { }
    public TransferResponse(bool success, string message)
    {
        IsSuccess = success;
        Message = message;
    }
}