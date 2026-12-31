using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using Mc.Mall.Code;

namespace Mc.PayCenter.Util
{
    public static class ResponseBuilder
    {
        public static TResponse Create<TResponse, TData>(ResponseCode code, TData data) where TResponse : ResponseModel<TData, int>, new()
        {
            var res = new TResponse();
            res.Code = (int)code;
            res.Message = code.GetDesc();
            res.Data = data;
            return res;
        }

        public static TResponse Create<TResponse>(ResponseCode code) where TResponse : ResponseModel<int>, new()
        {
            return new TResponse { Code = (int)code, Message = code.GetDesc() };
        }
    }
}
