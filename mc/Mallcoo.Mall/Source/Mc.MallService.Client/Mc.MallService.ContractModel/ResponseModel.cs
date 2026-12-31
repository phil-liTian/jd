using Mc.Mall.Service.ContractModel;
using System.Runtime.Serialization;

namespace Mc.MallService.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<BizResult<TData>, int>
    {
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "d")]
        public override BizResult<TData> Data { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}
