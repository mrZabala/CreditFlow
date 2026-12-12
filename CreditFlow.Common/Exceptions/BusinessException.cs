using System;
using System.Net;

namespace CreditFlow.Common.Exceptions
{
    public class BusinessException : Exception
    {
        public string Code { get; }
        public HttpStatusCode StatusCode { get; }

        public BusinessException(string code, string message, HttpStatusCode statusCode = HttpStatusCode.BadRequest) : base(message)
        {
            Code = code;
            StatusCode = statusCode;
        }
    }
}
