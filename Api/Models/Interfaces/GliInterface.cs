using Api.Dtos;

namespace Api.Models.Interfaces
{
    public interface GliInterface
    {
        Task<GliResponse> Gli(GliRequest request);
    }
}
