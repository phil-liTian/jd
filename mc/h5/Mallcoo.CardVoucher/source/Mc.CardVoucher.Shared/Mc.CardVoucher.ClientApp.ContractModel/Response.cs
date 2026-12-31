using System.Runtime.Serialization;
using Mc.CardVoucher.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 接口结果返回 (补充Mc.CardVoucher.ContractModel)
    /// </summary>
    [DataContract]
    public class Response<T>: ResponseModel<T, Code>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override Code Code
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
    public class Response : ResponseModel<Code>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        [DataMember(Name = "m")]
        public override Code Code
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
