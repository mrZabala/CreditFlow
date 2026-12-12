namespace CreditFlow.BussinesLogic.Dtos.Auth
{
    public class AuthResponseDto
    {
        public string Token { get; set; }
        public UserResponseDto User { get; set; }
    }
}
