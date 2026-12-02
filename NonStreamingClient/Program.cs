using System.Diagnostics;
using Microsoft.SemanticKernel;
using PromptInvoker.Shared;

Kernel kernel = Kernel.CreateBuilder()
    .AddOpenAIChatCompletion(
        modelId: "gpt-5",
        apiKey: Environment.GetEnvironmentVariable("OpenAI__ApiKey")!,
        endpoint: new Uri(Environment.GetEnvironmentVariable("OpenAI__Endpoint")!))
    .Build();

int count = 100;
string descriptor = "a funny company name";

IAsyncEnumerable<string> names = kernel.GenerateMany<string>(count, descriptor);

List<long> times = new List<long>();
Stopwatch stopWatch = Stopwatch.StartNew();

await foreach (string name in names)
{
    Console.WriteLine(name);
    times.Add(stopWatch.ElapsedMilliseconds);
}

Console.WriteLine(new string('-', 10));
Console.WriteLine($"Time to First Token (TTFT): {times[0] / 1_000}s");
