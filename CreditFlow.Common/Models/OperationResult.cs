namespace CreditFlow.Common.Models
{
    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public ErrorResponse Error { get; set; }

        public static OperationResult<T> Ok(T data, string message = "Operación exitosa") => new OperationResult<T> { Success = true, Message = message, Data = data };
        public static OperationResult<T> Fail(ErrorResponse error) => new OperationResult<T> { Success = false, Message = error.Message, Error = error };
    }
}
