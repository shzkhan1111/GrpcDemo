using Grpc.Core;
using GrpcDemo;

namespace GrpcDemo.Services
{
    public class GreeterService : Greeter.GreeterBase
    {
        private readonly ILogger<GreeterService> _logger;
        public GreeterService(ILogger<GreeterService> logger)
        {
            _logger = logger;
        }

        public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
        {
            return Task.FromResult(new HelloReply
            {
                Message = "Hello " + request.Name
            });
        }
        public override Task<HelloReply> SayGoodbye(HelloRequest request, ServerCallContext context)
        {
            return Task.FromResult(new HelloReply
            {
                Message = "Goodbye " + request.Name
            });
        }
        public override async Task StreamGreetings(HelloRequest request, IServerStreamWriter<HelloReply> responseStream, ServerCallContext context)
        {
            for (int i = 0; i < 10; i++)
            {
                if (context.CancellationToken.IsCancellationRequested)
                {
                    Console.WriteLine("Client canceled the request.");
                    break;
                }
                await responseStream.WriteAsync(new HelloReply
                {
                    Message = $"Hello {request.Name}, message #{i + 1}"
                });

                //simulate delayed response
                await Task.Delay(750); 
            }
        }

        public override async Task<HelloReply> ClientStreamGreetings(
            IAsyncStreamReader<HelloRequest> requestStream,
            ServerCallContext context
            )
        {
            var names = new List<string>();
            await foreach (var message in requestStream.ReadAllAsync())
            {
                names.Add(message.Name);
            }
            var combinedMessage = "Hello " + string.Join(", ", names);

            return new HelloReply
            {
                Message = combinedMessage
            };
        }
    }
}
