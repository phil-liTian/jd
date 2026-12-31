using System.Runtime.Serialization;
using Raven.Rpc.IContractModel;

namespace Mc.MeiTuan.ContractModel
{
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }

        public ResponseModel()
        {
            Code = 200;
            Message = "success";
        }
    }
    [DataContract]
    public class ResponseModel<TData> : ResponseModel<TData, int>
    {
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }

        [DataMember(Name = "data")]
        public override TData Data { get; set; }

        public ResponseModel()
        {
            Code = 200;
            Message = "success";
        }
    }
}