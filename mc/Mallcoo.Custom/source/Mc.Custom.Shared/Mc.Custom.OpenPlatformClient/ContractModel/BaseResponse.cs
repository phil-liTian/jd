using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mc.Custom.OpenPlatformClient.ContractModel
{
    [DataContract]
    public class BaseResponse : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseResponse()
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
    public class BaseResponse<T> : BaseResponse {
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [DataMember(Name = "Data")]
        public T Data { get; set; }
    }

}
