using Volo.Abp;

namespace MEALTeam.KoboToolboxClients;

public class KoboToolboxApiException : BusinessException
{
    public int StatusCode { get; }
    public KoboToolboxApiException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
