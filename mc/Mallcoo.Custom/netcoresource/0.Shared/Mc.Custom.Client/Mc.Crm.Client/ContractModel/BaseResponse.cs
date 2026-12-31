using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Mc.Crm.Client.ContractModel
{
    [DataContract]
    public class ResponseModel<TData> : ResponseModel
    {
        /// <summary>
        /// 响应数据
        /// </summary>
        [DataMember(Name = "data")]
        public TData Data { get; set; }

    }

    /// <summary>
    /// 响应基类
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "result_code")]
        public override int Code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [DataMember(Name = "result_msg")]
        public override string Message { get; set; }
    }
}
