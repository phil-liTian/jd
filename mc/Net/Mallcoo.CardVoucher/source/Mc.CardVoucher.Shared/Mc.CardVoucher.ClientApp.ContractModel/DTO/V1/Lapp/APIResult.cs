using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp
{
    /// <summary>
    /// 返回结果
    /// </summary>
    [DataContract]
    public class APIResult<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 返回代码
        /// </summary>        
        [DataMember(Name = "code", Order = 0)]
        public override int Code { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        [DataMember(Name = "msg", Order = 1)]
        public override string Message { get; set; }

        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "data", Order = 2)]
        public override T Data
        {
            get
            {
                return base.Data;
            }

            set
            {
                base.Data = value;
            }
        }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public APIResult()
        {

        }
    }

    /// <summary>
    /// 返回结果
    /// </summary>
    [DataContract]
    public class APIResult : ResponseModel<int>
    {
        /// <summary>
        /// 返回代码
        /// </summary>        
        [DataMember(Name = "code", Order = 0)]
        public override int Code { get; set; }

        /// <summary>
        /// 返回描述
        /// </summary>
        [DataMember(Name = "msg", Order = 1)]
        public override string Message { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public APIResult()
        {

        }
    }
}
