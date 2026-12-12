using System;
using CreditFlow.Common.Exceptions;
using CreditFlow.Common.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CreditFlow.Filters
{
    public sealed class GlobalExceptionFilterAttribute : ExceptionFilterAttribute
    {
        public override void OnException(ExceptionContext context)
        {
            if (context.Exception is BusinessException businessException)
            {
                context.Result = new ObjectResult(new ErrorResponse
                {
                    Code = businessException.Code,
                    Message = businessException.Message,
                    StatusCode = (int)businessException.StatusCode,
                    Timestamp = DateTime.UtcNow
                }) { StatusCode = (int)businessException.StatusCode };
                context.ExceptionHandled = true;
                return;
            }
            context.Result = new ObjectResult(new ErrorResponse
            {
                Code = "ERR_INTERNAL",
                Message = "Ha ocurrido un error interno.",
                StatusCode = 500,
                Timestamp = DateTime.UtcNow
            }) { StatusCode = 500 };
            context.ExceptionHandled = true;
        }
    }
}
