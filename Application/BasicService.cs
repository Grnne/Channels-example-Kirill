using Channels.Domain.Interfaces;

namespace Channels.Application;

public class BasicService(IEnumerable<IBaseGateway> gateways)
{
    public string ConnectChannel(int id)
    {
        var gate = SelectGateway(id);
        return gate.TryConnect();
    }

    public string DisconnectChannel(int id)
    {
        var gate = SelectGateway(id);
        return gate.TryDisconnect();
    }

    private IBaseGateway SelectGateway(int id)
    {
        var gateway = gateways.ElementAtOrDefault(id - 1);

        return gateway ?? throw new NotImplementedException();
    }
}