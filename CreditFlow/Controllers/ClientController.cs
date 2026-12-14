using AutoMapper;
using CreditFlow.BussinesLogic.Dtos.Clients;
using CreditFlow.BussinesLogic.Services.Abstract;
using CreditFlow.Common.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace CreditFlow.Controllers
{
    [ApiController]
    [Route("api/clients")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;
        private readonly IMapper _mapper;

        public ClientsController(IClientService clientService, IMapper mapper)
        {
            _clientService = clientService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
        {
            var clients = await _clientService.GetAllAsync(cancellationToken);
            return Ok(clients);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
        {
            var client = await _clientService.GetByIdAsync(id, cancellationToken);
            return Ok(client);
        }

        [HttpGet("by-document/{documentNumber}")]
        public async Task<IActionResult> GetByDocumentNumber(string documentNumber, CancellationToken cancellationToken = default)
        {
            var client = await _clientService.GetByDocumentNumberAsync(documentNumber, cancellationToken);
            if (client == null || client.IsDeleted)
                throw new BusinessException("CLIENT_002", $"No se encontró ningún cliente con el documento '{documentNumber}'.", HttpStatusCode.NotFound);

            return Ok(_mapper.Map<ClientResponseDto>(client));
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Analyst")]
        public async Task<IActionResult> Create([FromBody] CreateClientDto request, CancellationToken cancellationToken = default)
        {
            var created = await _clientService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Analyst")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateClientDto request, CancellationToken cancellationToken = default)
        {
            var updated = await _clientService.UpdateAsync(id, request, cancellationToken);
            return Ok(updated);
        }
    }
}