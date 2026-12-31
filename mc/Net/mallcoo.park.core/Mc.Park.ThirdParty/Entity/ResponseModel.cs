using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 1;
        }

        public override int Code { get; set; }

        public override string Message { get; set; }
    }


    public class ResponseModel<TData> : ResponseModel<TData, int>
    {
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        public override int Code { get; set; }

        public override TData Data { get; set; }

        public override string Message { get; set; }

        public override List<KeyValue<string, string>> Extension { get; set; }
    }

    public class ResponseModelV3 : Raven.Rpc.IContractModel.ResponseModel<string>
    {
        public ResponseModelV3()
        {
           
        }

        public string code { get; set; }

        public string message { get; set; }
    }
}
