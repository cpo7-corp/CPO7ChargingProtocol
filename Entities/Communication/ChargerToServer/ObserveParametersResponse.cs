using Entities.Communication.Common;

namespace Entities.Communication.ChargerToServer
{
    public class ObserveParametersResponse : SocketResponse
    {

    }

    public enum ObserveParameterCodeEnum : byte
    {
        Ok,
        Rejected,
    }



}