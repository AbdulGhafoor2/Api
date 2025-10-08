using Api.Dtos;

namespace Api.Models.Interfaces
{
    public interface GocInterface
    {
        Task<GocResponse> Goc(GocRequest request);
    }
}
