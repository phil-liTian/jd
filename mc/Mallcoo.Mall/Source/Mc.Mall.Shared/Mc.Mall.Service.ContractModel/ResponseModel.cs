using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;

namespace Mc.Mall.Service.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 1;
            // Header = new Raven.Rpc.IContractModel.Header();
        }
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    public class RequestModel : Raven.Rpc.IContractModel.RequestModel
    {
        public RequestModel()
        {
            Header = new Raven.Rpc.IContractModel.Header();
        }
        /// <summary>
        /// 项目类型
        /// </summary>
        //[DataMember(Name = "PT")]
        //public long ProjectType { get; set; }
    }
}
