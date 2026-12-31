using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.Service.ContractModel;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel
{
    public static class ResponseBuilder
    {
        public static ResponseModel Create(ClientCode code,string msg="")
        {
            return new ResponseModel { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ?code.Description():msg };
        }
        public static ResponseModel<TData> Create<TData>(ClientCode code)
        {
            return new ResponseModel<TData> { Code = (int)code, Message = code.Description() };
        }
        public static ResponseModel<TData> Create<TData>(ClientCode code, string msg = "")
        {
            return new ResponseModel<TData> { Code = (int)code, Message = string.IsNullOrWhiteSpace(msg) ? code.Description() : msg };
        }
        public static ResponseModel<TData> Create<TData>(ClientCode code, TData data)
        {
            return new ResponseModel<TData> { Code = (int)code, Message = code.Description(), Data = data };
        }
    }
}
