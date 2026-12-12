using System;
using CreditFlow.Common.Enums;
namespace CreditFlow.BussinesLogic.Dtos.Payments
{
    public class PaymentResponseDto : CreatePaymentDto 
    { 
        public int Id { get; set; } 
        public string ReceiptNumber { get; set; } }
}
