using Mc.Coupon.Weixin.MP.Code;

namespace Mc.Coupon.Weixin.MP.ContractModel
{
    public static class ResponseBuilder
    {
        public static MPResponse Create(MPCode code,string msg="")
        {
            return new MPResponse { Code = code, Message = string.IsNullOrEmpty(msg)?code.Description(): msg };
        }
        public static MPResponse<TData> Create<TData>(MPCode code, string msg = "")
        {
            return new MPResponse<TData> { Code = code, Message = string.IsNullOrEmpty(msg) ? code.Description():msg };
        }
        public static MPResponse<TData> Create<TData>(MPCode code,  TData data,string msg = "")
        {
            return new MPResponse<TData> { Code = code, Message = string.IsNullOrEmpty(msg) ? code.Description():msg, Data = data };
        }

       

    }
}
