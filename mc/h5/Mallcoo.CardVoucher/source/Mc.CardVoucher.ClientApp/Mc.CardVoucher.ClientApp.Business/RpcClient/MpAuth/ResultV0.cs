using Mc.CardVoucher.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.Business.RpcClient.MpAuth
{
    /// <summary>
    /// java resultV0返回
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class ResultV0<T> : ResponseModel<T, int>
    {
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

    [DataContract]
    public class ResultV0 : ResponseModel<int>
    {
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
