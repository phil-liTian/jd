using Mc.MPUserIdentity.Code;
using Raven.Rpc.IContractModel;

namespace Mc.MPUserIdentity.ContractModel.AppAuth
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse<T> : ResponseModel<T, CodeEnum>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override CodeEnum Code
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

        /// <summary>
        /// 构造函数
        /// </summary>
        public APIResponse()
        {
            this.Code = CodeEnum.Success;
            this.Message = this.Code.GetDescription();
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse : ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override CodeEnum Code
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

        /// <summary>
        /// 构造函数
        /// </summary>
        public APIResponse()
        {
            this.Code = CodeEnum.Success;
            this.Message = this.Code.GetDescription();
        }
    }
}
