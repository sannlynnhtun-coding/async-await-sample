# Async Await Sample

A .NET 10 console app that demonstrates how C# starts asynchronous work and how the placement of `await` affects which operations can overlap. The sample uses simulated transfers with timestamped logs and an HTTP request to a birds API.

## Run the sample

From the repository root, use the .NET 10 SDK.

```sh
dotnet run --project AsyncAwaitSample.csproj
```

The console pauses twice for input. At the first pause, let the transfer logs appear, then press Enter to start the next phase. Press Enter again after the final message to exit. The birds API call needs an internet connection.

## Workflow

```mermaid
flowchart TD
    A["Create two transfer requests"] --> B["Start both transfers"]
    B --> C["Pause for Enter while transfers can overlap"]
    C --> D["Start the birds HTTP request"]
    D --> E["Await the first transfer"]
    E --> F["Start and await the second transfer"]
    F --> G["Start another pair of transfers"]
    G --> H["Await the birds response"]
    H --> I{"Successful HTTP status?"}
    I -->|Yes| J["Print the response body"]
    I -->|No| K["Print the HTTP status"]
    J --> L["Print the final message and wait for Enter to exit"]
    K --> L
    D -.-> M["HTTP can progress during the transfers"]
    G -.-> N["The last pair can still be running at the final message"]
```

1. [Program.cs](Program.cs) creates two transfer requests and starts both by calling `TransferService.Execute` twice before awaiting either task. Their delays can overlap while the console waits for Enter. Compare the timestamps and request IDs to see how their logs interleave.
2. After the first pause, the program starts the birds HTTP request and saves its task. It then awaits two more transfers one at a time. The second transfer starts after the first finishes, while the HTTP request can make progress during both.
3. The program starts another pair of transfer tasks, then awaits the birds response and prints the response body or HTTP status. The `Task.WhenAll` call and result printing for the last pair are commented out. The final message can appear while those transfers are still running.
4. [TransferService.cs](TransferService.cs) returns an unsuccessful response for an amount of zero or less. For a valid amount, it uses two randomized delays and logs when the simulated transfer starts and finishes. It returns a successful response when the simulation completes.

To wait for both tasks that have already started, use `await Task.WhenAll(task1, task2)`. Awaiting the first service call before making the second runs the calls sequentially.
