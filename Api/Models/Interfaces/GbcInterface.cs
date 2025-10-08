using Api.Dtos;

namespace Api.Models.Interfaces
{
    public interface GbcInterface
    {
        Task<GbcResponse> Gbc(GbcRequest request);
    }
}
