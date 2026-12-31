using Mc.Mall.Code;
using Mc.Tuan.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Util
{
    public static class ResponseBuilder
    {
        public static ResponseModel<TData, int> Create<TData>(APIResponseCode code)
        {
            return new ResponseModel<TData, int> { Code = (int)code, Message = code.GetDesc() };
        }
        public static ResponseModel<TData, int> Create<TData>(APIResponseCode code,params object[] errMsg)
        {
            return new ResponseModel<TData, int> { Code = (int)code, Message = string.Format(code.GetDesc(),errMsg) };
        }

        public static ResponseModel<TData, int> Create<TData>(APIResponseCode code, TData data)
        {
            return new ResponseModel<TData, int> { Code = (int)code, Message = code.GetDesc(), Data = data };
        }

        public static ResponseModel<int> Create(APIResponseCode code)
        {
            return new ResponseModel<int> { Code = (int)code, Message = code.GetDesc() };
        }

        public static TResponse CreateCustomResponse<TResponse>(APIResponseCode code) where TResponse : ResponseModel<int>, new()
        {
            return new TResponse { Code = (int)code, Message = code.GetDesc() };
        }

        public static TResponse CreateCustomResponse<TResponse, TData>(APIResponseCode code, TData data) where TResponse : ResponseModel<TData, int>, new()
        {
            return new TResponse { Code = (int)code, Message = code.GetDesc(), Data = data };
        }

        public static TResponse CreateCustomResponse<TResponse, TData>(APIResponseCode code) where TResponse : ResponseModel<TData, int>, new()
        {
            return new TResponse { Code = (int)code, Message = code.GetDesc() };
        }
    }
}
