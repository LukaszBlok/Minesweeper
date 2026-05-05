using Common;
using Grpc.Net.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Klient
{
    internal class ServerClient : IDisposable
    {
        private GrpcChannel _channel;

        public ServerClient()
        {
            _channel = GrpcChannel.ForAddress("https://localhost:7042");
        }

        public async Task<string> Test()
        {
            var client = new Greeter.GreeterClient(_channel);
            var reply =  await client.SayHelloAsync(
                      new HelloRequest { Name = "GreeterClient" });

            return reply.Message;
        }

        public void Dispose()
        {
            _channel?.Dispose();
        }
    }
}
