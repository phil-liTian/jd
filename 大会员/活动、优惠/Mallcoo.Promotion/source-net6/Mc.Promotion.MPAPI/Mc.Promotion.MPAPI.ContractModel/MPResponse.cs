using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class MPResponse<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 默认
        /// </summary>
        public MPResponse()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get
            {
                return base.Code;
            }

            set
            {
                base.Code = value;
            }
        }

        /// <summary>
        /// 返回数据
        /// </summary>
        [DataMember(Name = "d")]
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
        /// 返回状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message
        {
            get
            {
                return base.Message;
            }

            set
            {
                base.Message = value;
            }
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    [DataContract]
    public class MPResponse : ResponseModel<int>
    {
        /// <summary>
        /// 默认
        /// </summary>
        public MPResponse()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get
            {
                return base.Code;
            }

            set
            {
                base.Code = value;
            }
        }

        /// <summary>
        /// 返回状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message
        {
            get
            {
                return base.Message;
            }

            set
            {
                base.Message = value;
            }
        }
    }
}
