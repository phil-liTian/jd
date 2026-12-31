using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    [DataContract]
    public class CommonBaseResponse : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public CommonBaseResponse()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "Code")]
        public override int Code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [DataMember(Name = "Message")]
        public override string Message { get; set; }
    }


    [DataContract]
    public class CommonBaseResponse<T> : CommonBaseResponse
    {
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "Data")]
        public T Data { get; set; }
    }
}
