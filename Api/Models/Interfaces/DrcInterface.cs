using Api.Dtos;

namespace Api.Models.Interfaces
{
    public interface DrcInterface
    {
        Task<DrcResponse> Drc(DrcRequest request);
    }
}
