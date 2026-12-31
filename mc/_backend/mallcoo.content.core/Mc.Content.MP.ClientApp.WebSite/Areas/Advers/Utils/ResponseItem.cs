using System.Runtime.Serialization;

namespace Mc.Content.MP.ClientApp.WebSite.Areas.Advers.Utils
{
    [DataContract]
    public class ResponseItem<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public ResponseItem()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "data")]
        public override TData Data { get; set; }

        [DataMember(Name = "message")]
        public override string Message { get; set; }
    }
    [DataContract]
    public class ResponseItem : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseItem()
        {
            Code = 1;
        }
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "message")]
        public override string Message { get; set; }
    }

}
