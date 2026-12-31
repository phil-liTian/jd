using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Base
{

    /// <summary>
    /// BasePageResponse
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class BasePageResponse<T> : BaseResponse
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public BasePageResponse()
        {
            Code = 1;
            Data = new List<T>();
            Message = "";
        }
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember(Name = "d")]
        public List<T> Data { get; set; }
        /// <summary>
        /// code
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }
        /// <summary>
        /// 总记录数
        /// </summary>
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }
}
