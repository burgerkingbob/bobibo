using Vnc.Common.Connection.Messages.Responses;
using Vnc.Server.Connection;
using Vnc.Server.ReverseProxy;

namespace Vnc.Server.Handlers;

public interface IServerEvents
{
    void AddClientToListView(Client client, AuthResponse message);

    void DeleteClientFromListView(Client client);

    void AddSocksToListView(SocksServer server);

    void SelectSocksItemBySocksServer(SocksServer server);
}
