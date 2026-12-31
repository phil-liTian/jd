using System.Runtime.Serialization;

namespace Mc.PayCenter.MP.Models
{
    [DataContract]
    public class ResponseModelOld<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public ResponseModelOld()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember]
        public override int Code { get; set; }

        [DataMember]
        public override TData Data { get; set; }

        [DataMember]
        public override string Message { get; set; }

        public static ResponseModelOld<TData> Success(TData data)
        {
            return new ResponseModelOld<TData>()
            {
                Code = 1,
                Data = data,
                Message = "成功"
            };
        }
    }

    [DataContract]
    public class ResponseModelOld : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember]
        public override int Code { get; set; }

        [DataMember]
        public override string Message { get; set; }
    }
}