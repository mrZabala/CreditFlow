using System.Net;
using CreditFlow.Common.Constants;

namespace CreditFlow.Common.Exceptions
{
    public static class ErrorCatalog
    {
        public static BusinessException Create(string code, params object[] args)
        {
            switch (code)
            {
                case ErrorCodes.InvalidCredentials:
                    return new BusinessException(code, "Las credenciales proporcionadas no son válidas.", HttpStatusCode.Unauthorized);
                case ErrorCodes.UserInactiveOrBlocked:
                    return new BusinessException(code, "El usuario está inactivo o bloqueado.", HttpStatusCode.Forbidden);
                case ErrorCodes.EmailOrUsernameAlreadyRegistered:
                    return new BusinessException(code, "El email o username ya está registrado.", HttpStatusCode.Conflict);
                case ErrorCodes.RoleNotFound:
                    return new BusinessException(code, "No se encontró el rol solicitado.", HttpStatusCode.NotFound);
                case ErrorCodes.ClientNotFound:
                    return new BusinessException(code, string.Format("No se encontró el cliente con ID {0}.", args), HttpStatusCode.NotFound);
                case ErrorCodes.ClientDocumentAlreadyExists:
                    return new BusinessException(code, string.Format("Ya existe un cliente registrado con el documento '{0}'.", args), HttpStatusCode.Conflict);
                case ErrorCodes.ClientBlocked:
                    return new BusinessException(code, "El cliente se encuentra bloqueado por riesgo crediticio.", HttpStatusCode.BadRequest);
                case ErrorCodes.InsufficientCreditLimit:
                    return new BusinessException(code, "El monto solicitado excede el límite de crédito disponible del cliente.", HttpStatusCode.BadRequest);
                case ErrorCodes.LoanProductNotFound:
                    return new BusinessException(code, string.Format("No se encontró el producto financiero con ID {0}.", args), HttpStatusCode.NotFound);
                case ErrorCodes.InvalidLoanTerm:
                    return new BusinessException(code, string.Format("El plazo debe estar entre {0} y {1} meses.", args), HttpStatusCode.BadRequest);
                case ErrorCodes.LoanNotFound:
                    return new BusinessException(code, string.Format("No se encontró el préstamo con ID {0}.", args), HttpStatusCode.NotFound);
                case ErrorCodes.LoanInvalidStatusTransition:
                    return new BusinessException(code, "La operación no es válida para el estado actual del préstamo.", HttpStatusCode.BadRequest);
                case ErrorCodes.LoanAlreadyPaid:
                    return new BusinessException(code, "El préstamo ya se encuentra saldado en su totalidad.", HttpStatusCode.BadRequest);
                case ErrorCodes.InvalidPaymentAmount:
                    return new BusinessException(code, "El monto del pago debe ser mayor a cero.", HttpStatusCode.BadRequest);
                case ErrorCodes.PaymentExceedsBalance:
                    return new BusinessException(code, "El monto abonado supera el saldo total pendiente del préstamo.", HttpStatusCode.BadRequest);
                default:
                    return new BusinessException("ERR_UNKNOWN", "Ha ocurrido un error de negocio inesperado.", HttpStatusCode.InternalServerError);
            }
        }
    }
}
