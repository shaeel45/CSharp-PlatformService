using PlatformServices.Models;

namespace PlatformServices.SyncDataServices.Http
{
    public interface HttpCommandDataClient : ICommandDataClient
    {
        Task SendPlatformToCommand(PlatformReadDto plat);
    }

    public interface ICommandDataClient
    {
    }
}