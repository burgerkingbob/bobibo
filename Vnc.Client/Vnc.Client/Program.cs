using System.Net;

namespace Vnc.Client;

internal static class Program
{
    private static void Main()
    {
        var application = new ClientApplication(IPAddress.Loopback, 1000);
        application.RunAsync().GetAwaiter().GetResult();
    }
}
