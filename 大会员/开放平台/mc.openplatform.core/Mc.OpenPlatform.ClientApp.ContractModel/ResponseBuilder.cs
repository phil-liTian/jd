using Mc.OpenPlatform.ClientApp.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel
{
    public static class ResponseBuilder
    {
        public static APIResponse Create(ClientCode code, string msg = "")
        {
            return new APIResponse { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg };
        }
        public static APIResponse<TData> Create<TData>(ClientCode code, string msg = "")
        {
            return new APIResponse<TData> { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg };
        }
        public static APIResponse<TData> Create<TData>(ClientCode code, TData data, string msg = "")
        {
            return new APIResponse<TData> { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg, Data = data };
        }
        public static APIResponse<TData> Success<TData>(TData data)
        {
            return new APIResponse<TData> { Code = 1, Data = data };
        }
    }
}
