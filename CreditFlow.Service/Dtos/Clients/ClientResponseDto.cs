namespace CreditFlow.BussinesLogic.Dtos.Clients
{
    public class ClientResponseDto : CreateClientDto
    {
        public int Id { get; set; }
        public bool Active { get; set; }
    }
}
