using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Mc.MallcooPayOrder.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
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
        /// <summary>
        /// 
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [DataMember(Name = "d")]
        public override TData Data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}
