namespace Channels.Domain.Interfaces;

public interface IBaseGateway
{
    public string TryConnect();
    public string TryDisconnect();
}