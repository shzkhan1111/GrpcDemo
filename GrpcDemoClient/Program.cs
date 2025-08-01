using Grpc.Core;
using Grpc.Net.Client;
using GrpcDemo;

var channel = GrpcChannel.ForAddress("https://localhost:7290");
var client = new Greeter.GreeterClient(channel);

var reply = await client.SayHelloAsync(new HelloRequest { Name = "Shahzaib" });

Console.WriteLine("Response from gRPC: " + reply.Message);

var goodbyeReply = await client.SayGoodbyeAsync(new HelloRequest { Name = "Shahzaib" });
Console.WriteLine("Goodbye: " + goodbyeReply.Message);

using var cts = new CancellationTokenSource();

using var call = client.StreamGreetings(new HelloRequest { Name = "Shahzaib" } , cancellationToken: cts.Token);

//await foreach(var response in stream.ResponseStream.ReadAllAsync())
//{
//    Console.WriteLine("Received: " + response.Message);
//}
var responseTask = Task.Run(async () =>
{
    await foreach (var response in call.ResponseStream.ReadAllAsync(cts.Token))
    {
        Console.WriteLine(response.Message);
    }
});

await Task.Delay(1000);
cts.Cancel();
Console.ReadLine();