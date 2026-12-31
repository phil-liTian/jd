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
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {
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
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, CodeEnum>
    {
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
