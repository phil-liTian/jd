using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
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
    public class PorscheResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public PorscheResponseModel()
        {
            //默认为成功
            Code = 200;
            Message = "success";
        }

        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "data")]
        public override TData Data { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }
    }

    [DataContract]
    public class PorscheResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public PorscheResponseModel()
        {
            //默认为成功
            Code = 200;
            Message = "success";
        }
        [DataMember(Name = "code")]
        public override int Code { get; set; }

        [DataMember(Name = "msg")]
        public override string Message { get; set; }
    }


    [DataContract]
    public class YiDongResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public YiDongResponseModel()
        {
            //默认为成功
            ResultCode = "0000";
            Message = "成功";
        }
        [DataMember(Name = "resultCode")]
        public string ResultCode { get; set; }

        [DataMember(Name = "message")]
        public override string Message { get; set; }
    }
}
