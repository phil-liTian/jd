
using Mc.Custom.ClientApp.Service.ContractModel.Code;
using Mc.Mall.Enum;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public static class ResponseBuilder
    {
        public static CouponBaseResponse Create(ClientCode code,string msg="")
        {
            return new CouponBaseResponse { Code = (int)code, Message =string.IsNullOrWhiteSpace(msg)? code.Description(): msg };
        }
        public static CouponBaseResponse<TData> Create<TData>(ClientCode code, string msg = "")
        {
            return new CouponBaseResponse<TData> { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg };
        }
        public static CouponBaseResponse<TData> Create<TData>(ClientCode code, TData data,string msg="")
        {
            return new CouponBaseResponse<TData> { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg, Data = data };
        }

    }
}
