using System.Runtime.Serialization;

namespace Mc.InvoiceCenter.ClientApp.Service.ContractModel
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
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }

    [DataContract]
    public class NoSerResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "message")]
        public override string Message { get; set; }
    }
}
