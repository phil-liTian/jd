using Raven.Rpc.IContractModel;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    //[DataContract]
    public class CouponBaseResponse<T> : ResponseModel<T, int>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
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
    //[DataContract]
    public class CouponBaseResponse : ResponseModel<int>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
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
