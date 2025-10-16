using Channels.Application;
using Microsoft.AspNetCore.Mvc;

namespace Channels.Controllers;

[ApiController]
[Route("api/[controller]/[action]/{id:int}")]
public class BasicController(BasicService service) : ControllerBase
{
    [HttpPost("")]
    public string Connect(int id)
    {
        return service.ConnectChannel(id);
    }

    [HttpPost("")]
    public string Disconnect(int id)
    {
        return service.DisconnectChannel(id);
    }
}