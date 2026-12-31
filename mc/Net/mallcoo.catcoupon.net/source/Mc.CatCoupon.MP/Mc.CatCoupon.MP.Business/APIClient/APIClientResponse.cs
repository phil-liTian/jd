using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.CatCoupon.MP.Business.APIClient
{
    public class Response : ResponseModel<int>
    {
        public Response()
        { }

        public Response(int code, string des, bool success)
        {
            Code = code;
            Des = des;
            Success = success;
        }

        public override int Code { get; set; }

        public string Des { get; set; }

        public bool Success { get; set; }
    }

    public class Response<T> : Response
    {
        public Response() { }
        public Response(int code, string des, bool success, T data) : base(code, des, success)
        {
            Data = data;
        }
        public T Data { get; set; }
    }
}
