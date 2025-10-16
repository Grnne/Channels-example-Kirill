using Channels.Domain.Interfaces;

namespace Channels.Infrastructure;

public class Gateway2 : IBaseGateway
{
    public bool Connected { get; set; } = false;

    public string TryConnect()
    {
        if (Connected) return "Ошибка";

        Connected = true;
        return "connected 2";

    }

    public string TryDisconnect()
    {
        if (!Connected) return "Ошибка";
        Connected = false;
        return "disconnected 2";
    }
}