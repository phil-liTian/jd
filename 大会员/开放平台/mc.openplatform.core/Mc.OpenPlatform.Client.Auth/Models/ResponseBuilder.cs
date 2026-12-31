using Mc.OpenPlatform.Client.Auth.Models.Enum;

namespace Mc.OpenPlatform.Client.Auth.Models
{
    public static class ResponseBuilder
    {
        public static Response Create(RstCode code,string msg="")
        {
            return new Response { Code = code, Message = string.IsNullOrEmpty(msg)?code.Description(): msg };
        }
        public static Response<TData> Create<TData>(RstCode code, string msg = "")
        {
            return new Response<TData> { Code = code, Message = string.IsNullOrEmpty(msg) ? code.Description():msg };
        }
        public static Response<TData> Create<TData>(RstCode code, TData data,string msg = "")
        {
            return new Response<TData> { Code = code, Message = string.IsNullOrEmpty(msg) ? code.Description():msg, Data = data };
        }
    }
}
