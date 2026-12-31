using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Code;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.ContractModel
{
    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse<T> : ResponseModel<T, APIClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override APIClientCode Code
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
            this.Code = APIClientCode.Success;
            this.Message = this.Code.Description();
        }
    }

    /// <summary>
    /// 接口结果返回
    /// </summary>
    public class APIResponse : ResponseModel<APIClientCode>
    {
        /// <summary>
        /// 返回状态
        /// </summary>
        public override APIClientCode Code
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
            this.Code = APIClientCode.Success;
            this.Message = this.Code.Description();
        }
    }
}
