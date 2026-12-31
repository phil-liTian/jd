using Mc.MPUserIdentity.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {

        [DataMember(Name = "m")]
        public override CodeEnum Code { get; set; }
        [DataMember(Name = "e")]
        public override string Message { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, CodeEnum>
    {
        [DataMember(Name = "m")]
        public override CodeEnum Code { get; set; }
        [DataMember(Name = "e")]
        public override string Message { get; set; }
        [DataMember(Name = "d")]
        public override TData Data { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public ResponseModel(TData data) : this()
        {
            Data = data;
        }
    }
}
