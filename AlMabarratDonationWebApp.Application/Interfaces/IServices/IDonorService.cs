using AlMabarratDonationWebApp.Application.DTO;
using System.Threading.Tasks;

namespace AlMabarratDonationWebApp.Application.Interfaces.IServices
{
    public interface IDonorService
    {
        Task<int> AddDonorAsync(CreateDonorDto donorCreateDto);
        Task UpdateDonorAsync(int donorId, UpdateDonorDto donorUpdateDto);
        Task<List<OrphanDto>> GetSponsoredOrphansByDonorIdAsync(int donorId);
        Task<List<DonorDto>> GetAllDonorsAsync();
        Task<UpdateDonorDto?> GetDonorForUpdateAsync(int donorId);
        Task<DonorDto?> GetDonorByIdAsync(int donorId);
        Task DeleteDonorAsync(int donorId, string reason);
        Task<DonorDto> GetByAppUserIdAsync(string appUserId);



    }

}
