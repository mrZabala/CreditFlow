using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using CreditFlow.BussinesLogic.Dtos.Clients;
namespace CreditFlow.BussinesLogic.Services.Abstract
{
    public interface IClientService { Task<ClientResponseDto> GetByIdAsync(int id, CancellationToken cancellationToken = default); Task<IReadOnlyList<ClientResponseDto>> GetAllAsync(CancellationToken cancellationToken = default); Task<ClientResponseDto> CreateAsync(CreateClientDto request, CancellationToken cancellationToken = default); Task<ClientResponseDto> UpdateAsync(int id, UpdateClientDto request, CancellationToken cancellationToken = default); }
}
