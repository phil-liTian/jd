

using Mc.Content.Code;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Pos.MP.ContractModel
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
