using Mc.Mall.MP.WebSite.Areas.API.Code;

namespace Mc.Mall.MP.WebSite.Areas.API.Model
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

        public static APIResponse Success(string msg = "")
        {
            return new APIResponse { Code = (int)ClientCode.Success, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Success.Description() : msg };
        }
        public static APIResponse Fail(string msg = "")
        {
            return new APIResponse { Code = (int)ClientCode.Fail, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Fail.Description() : msg };
        }

        public static APIResponse<TData> Success<TData>(string msg = "")
        {
            return new APIResponse<TData> { Code = (int)ClientCode.Success, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Success.Description() : msg };
        }
        public static APIResponse<TData> Fail<TData>(string msg = "")
        {
            return new APIResponse<TData> { Code = (int)ClientCode.Fail, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Fail.Description() : msg };
        }

        public static APIResponse<TData> Success<TData>(TData data, string msg = "")
        {
            return new APIResponse<TData> { Code = (int)ClientCode.Success, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Success.Description() : msg, Data = data };
        }
        public static APIResponse<TData> Fail<TData>(TData data, string msg = "")
        {
            return new APIResponse<TData> { Code = (int)ClientCode.Fail, Message = string.IsNullOrWhiteSpace(msg) ? ClientCode.Fail.Description() : msg, Data = data };
        }

    }
}
