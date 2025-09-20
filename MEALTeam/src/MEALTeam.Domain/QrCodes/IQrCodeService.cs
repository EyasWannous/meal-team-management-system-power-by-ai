using System.Threading.Tasks;
using Volo.Abp.Domain.Services;

namespace MEALTeam.QrCodes;

public interface IQrCodeService : IDomainService
{
    Task<byte[]> GeneratePngAsync(string data, int pixelsPerModule = 20, string? label = null);
}
