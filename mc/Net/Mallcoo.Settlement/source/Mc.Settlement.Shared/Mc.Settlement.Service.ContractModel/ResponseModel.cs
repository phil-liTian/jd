using System;
using System.Runtime.Serialization;

namespace Mc.Settlement.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        /// <summary>
        /// 
        /// </summary>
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

    /// <summary>
    /// 
    /// </summary>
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

    /// <summary>
    /// 
    /// </summary>
    public class RequestModel : Raven.Rpc.IContractModel.RequestModel
    {
        public RequestModel()
        {
            Header = new Raven.Rpc.IContractModel.Header();
        }
    }
}
