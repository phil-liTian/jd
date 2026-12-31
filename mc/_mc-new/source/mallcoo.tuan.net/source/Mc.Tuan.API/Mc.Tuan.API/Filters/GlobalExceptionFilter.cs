using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.Filters
{
    public class GlobalExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var exception = context.Exception;
            if (exception is FormatException)
            {
                context.Result = new ContentResult { Content = "格式异常", StatusCode = 400 };
            }
            else if (exception is ArgumentNullException)
            {
                context.Result = new ContentResult { Content = "参数不能为空", StatusCode = 400 };
            }
            else
            {
                context.Result = new ContentResult { Content = "服务器内部错误", StatusCode = 123 };
            }
        }
    }
}
