using Api.Dtos;

namespace Api.Models.Interfaces
{
    public interface DcsInterface
    {
        Task<DcsResponse> Dcs(DcsRequest request);
    }
}
